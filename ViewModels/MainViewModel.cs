using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using AirDesktop.Models;
using AirDesktop.Services;
using CommunityToolkit.WinUI.Notifications;

namespace AirDesktop.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        // ====================================================================
        // 1. TEMEL DOSYA VE KLASÖR YOLLARI
        // ====================================================================
        private readonly string _folderPath;
        private readonly string _notesFilePath;
        private readonly string _chatFilePath;
        private readonly string _settingsFilePath;

        // ====================================================================
        // 2. NOT YÖNETİMİ DEĞİŞKENLERİ
        // ====================================================================
        [ObservableProperty]
        private ObservableCollection<Note> _noteList = new();

        private Note _activeNote = new();
        public Note ActiveNote
        {
            get => _activeNote;
            set
            {
                SetProperty(ref _activeNote, value);
                IsEditMode = false; // Not değiştiğinde otomatik olarak Önizleme moduna geç
            }
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(EditVisibility))]
        [NotifyPropertyChangedFor(nameof(PreviewVisibility))]
        private bool _isEditMode = false;

        public Visibility EditVisibility => IsEditMode ? Visibility.Visible : Visibility.Collapsed;
        public Visibility PreviewVisibility => !IsEditMode ? Visibility.Visible : Visibility.Collapsed;

        [RelayCommand]
        private void ToggleEditMode() => IsEditMode = !IsEditMode;

        // ====================================================================
        // 3. KAI (AI) VE AYARLAR DEĞİŞKENLERİ
        // ====================================================================
        private IAiService _aiService;

        [ObservableProperty] private ObservableCollection<ChatMessage> _kaiMessages = new();
        [ObservableProperty] private string _userMessageInput = string.Empty;
        
        [ObservableProperty] private string _geminiApiKey = string.Empty;
        [ObservableProperty] private string _selectedGeminiModel = "gemini-2.5-flash";
        public ObservableCollection<string> AvailableGeminiModels { get; } = new() { "gemini-2.0-flash", "gemini-2.5-flash" };

        [ObservableProperty] private string _selectedAiAgent = "Note Assistant";
        public ObservableCollection<string> AvailableAiAgents { get; } = new() { "Note Assistant", "Creative Mind", "Academic Researcher", "Professional Strategist", "Student" };

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(MinimalAiVisibility))]
        private bool _isMinimalAiOpen = false;
        public Visibility MinimalAiVisibility => IsMinimalAiOpen ? Visibility.Visible : Visibility.Collapsed;
        
        [ObservableProperty] private string _minimalAiInput = string.Empty;

        [RelayCommand]
        private void ToggleMinimalAi() => IsMinimalAiOpen = !IsMinimalAiOpen;

        // ====================================================================
        // 4. AIRCONNECT KONTROL MERKEZİ (DASHBOARD) DEĞİŞKENLERİ
        // ====================================================================
        [ObservableProperty]
        private bool _isAirConnectEnabled = true;

        [ObservableProperty]
        private string _syncStatusMessage = "Sistem başlatılıyor...";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(PhoneConnectedVisibility))]
        private bool _isPhoneConnected = false;
        public Visibility PhoneConnectedVisibility => IsPhoneConnected ? Visibility.Visible : Visibility.Collapsed;

        [ObservableProperty]
        private string _connectedPhoneIp = string.Empty;

        [ObservableProperty]
        private string _connectionDurationText = "Bağlantı Yok";

        private DateTime? _connectionStartTime;
        private System.Timers.Timer _durationTimer;
        private readonly LocalNetworkService _udpService;
        private readonly TcpSyncService _tcpService;
        private readonly DispatcherQueue _dispatcherQueue;

        // ====================================================================
        // 5. KURUCU METOT (BAŞLATICI - CONSTRUCTOR)
        // ====================================================================
        public MainViewModel()
        {
            _dispatcherQueue = DispatcherQueue.GetForCurrentThread();

            // Klasör ve yolları oluştur
            _folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AirDesktop");
            Directory.CreateDirectory(_folderPath);
            _notesFilePath = Path.Combine(_folderPath, "notes.json");
            _chatFilePath = Path.Combine(_folderPath, "chat_history.json");
            _settingsFilePath = Path.Combine(_folderPath, "settings.json");

            // Verileri Yükle
            LoadSettings();
            _aiService = new GeminiAiService(GeminiApiKey, SelectedGeminiModel);
            LoadNotes();
            LoadChatHistory();

            // AirConnect Süre Sayacını Hazırla (Arka Plan Uyumlu)
            _durationTimer = new System.Timers.Timer(1000); // 1000 ms = 1 saniye
            _durationTimer.Elapsed += DurationTimer_Tick;

            // Ağ Servislerini Hazırla
            _udpService = new LocalNetworkService();
            _tcpService = new TcpSyncService();
            
            _udpService.OnDeviceConnected += OnDeviceConnectedToNetwork;
            _tcpService.OnNoteReceived += OnNoteReceivedFromNetwork;

            // AirConnect Açıksa Motorları Başlat
            if (IsAirConnectEnabled)
            {
                StartNetworkServices();
            }
        }

        // ====================================================================
        // 6. AIRCONNECT AĞ VE SENKRONİZASYON METOTLARI
        // ====================================================================
        
        // Arayüzdeki ToggleSwitch açılıp kapandığında otomatik tetiklenir
        partial void OnIsAirConnectEnabledChanged(bool value)
        {
            if (value) StartNetworkServices();
            else StopNetworkServices();
        }

        private void StartNetworkServices()
        {
            Task.Run(() => _udpService.StartListening());
            Task.Run(() => _tcpService.StartServer());
            SyncStatusMessage = "AirConnect aktif, cihaz aranıyor...";
            
            if (IsPhoneConnected)
            {
                _connectionStartTime = DateTime.Now;
                _durationTimer.Start();
            }
        }

        private void StopNetworkServices()
        {
            _udpService.StopListening();
            _tcpService.StopServer();
            IsPhoneConnected = false;
            ConnectedPhoneIp = string.Empty;
            _durationTimer.Stop();
            ConnectionDurationText = "AirConnect Kapalı";
            SyncStatusMessage = "AirConnect devre dışı bırakıldı.";
        }

        private void DurationTimer_Tick(object sender, System.Timers.ElapsedEventArgs e)
        {
            _dispatcherQueue?.TryEnqueue(() => 
            {
                if (IsPhoneConnected && _connectionStartTime.HasValue)
                {
                    var diff = DateTime.Now - _connectionStartTime.Value;
                    ConnectionDurationText = $"{diff.Hours:D2}:{diff.Minutes:D2}:{diff.Seconds:D2}";
                }
            });
        }

        private void OnDeviceConnectedToNetwork(string deviceIp)
        {
            _dispatcherQueue?.TryEnqueue(() => 
            {
                ConnectedPhoneIp = deviceIp;
                IsPhoneConnected = true;
                SyncStatusMessage = "Cihaz başarıyla bağlandı!";
                
                _connectionStartTime = DateTime.Now;
                _durationTimer.Start();
            });
        }

        private void OnNoteReceivedFromNetwork(Note incomingNote)
        {
            _dispatcherQueue?.TryEnqueue(() =>
            {
                incomingNote.LastModified = DateTime.Now;
                NoteList.Insert(0, incomingNote); 
                ActiveNote = incomingNote;        
                SaveNotes();                      
                SyncStatusMessage = $"Son eşleşme: {DateTime.Now:HH:mm}";

                new ToastContentBuilder()
                    .AddArgument("action", "viewNote")
                    .AddText("AirDesktop")
                    .AddText($"Yeni not alındı: {incomingNote.Title}")
                    .Show();
            });
        }

        [RelayCommand]
        private async Task SendNoteToPhoneAsync()
        {
            if (string.IsNullOrEmpty(ConnectedPhoneIp) || ActiveNote == null) return;
            try
            {
                var noteMap = new { Title = ActiveNote.Title ?? "İsimsiz Not", Content = ActiveNote.Content ?? "", FolderName = ActiveNote.FolderName ?? "Tüm Notlar" };
                string jsonString = JsonSerializer.Serialize(noteMap);

                using TcpClient client = new TcpClient();
                await client.ConnectAsync(ConnectedPhoneIp, 4890);
                using NetworkStream stream = client.GetStream();
                using StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)); 
                await writer.WriteLineAsync(jsonString);
                await writer.FlushAsync();
                
                await Task.Delay(100);
                new ToastContentBuilder().AddText("AirDesktop").AddText("Not başarıyla telefona gönderildi!").Show();
            }
            catch { }
        }

        // LIVE NOTES (CANLI AKIŞ) GÖNDERİCİSİ
        public async Task SendLiveStreamToPhoneAsync(string liveContent)
        {
            if (string.IsNullOrEmpty(ConnectedPhoneIp)) return;
            try
            {
                var noteMap = new { Title = "LIVE_SYNC_STREAM", Content = liveContent, FolderName = "" };
                string jsonString = JsonSerializer.Serialize(noteMap);

                using TcpClient client = new TcpClient();
                await client.ConnectAsync(ConnectedPhoneIp, 4890);
                using NetworkStream stream = client.GetStream();
                using StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)); 
                await writer.WriteLineAsync(jsonString);
                await writer.FlushAsync();
            }
            catch { /* Canlı akış kopmalarını yoksay */ }
        }

        // ====================================================================
        // 7. NOTLAR VE AYARLAR YÖNETİM METOTLARI
        // ====================================================================
        private void LoadSettings()
        {
            if (File.Exists(_settingsFilePath))
            {
                try
                {
                    string json = File.ReadAllText(_settingsFilePath);
                    using JsonDocument doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("GeminiApiKey", out JsonElement keyElement)) GeminiApiKey = keyElement.GetString() ?? string.Empty;
                    if (doc.RootElement.TryGetProperty("SelectedGeminiModel", out JsonElement modelElement)) SelectedGeminiModel = modelElement.GetString() ?? "gemini-2.5-flash";
                }
                catch { GeminiApiKey = string.Empty; SelectedGeminiModel = "gemini-2.5-flash"; }
            }
        }

        public void SaveSettings()
        {
            var settings = new { GeminiApiKey = this.GeminiApiKey, SelectedGeminiModel = this.SelectedGeminiModel };
            File.WriteAllText(_settingsFilePath, JsonSerializer.Serialize(settings));
            _aiService = new GeminiAiService(GeminiApiKey, SelectedGeminiModel);
        }

        private void LoadNotes()
        {
            try 
            {
                if (File.Exists(_notesFilePath))
                {
                    var loadedNotes = JsonSerializer.Deserialize<ObservableCollection<Note>>(File.ReadAllText(_notesFilePath));
                    if (loadedNotes != null && loadedNotes.Count > 0)
                    {
                        NoteList = loadedNotes;
                        ActiveNote = NoteList.First();
                        return;
                    }
                }
            }
            catch { }

            AddNewNote();
            ActiveNote.Title = "AirDesktop'a Hoş Geldiniz!";
            ActiveNote.Content = "Bu, AirDesktop'unuzdaki ilk notunuz. \n\nAirNote'dan Özellikler;\n· **Kai AI Asistanı**: *AirNote*'da tam entegre AI not asistanı burada da mevcut! \n· **Minimal AI**: Not yazarken tıkandığınız durumlarda sizlerin yardımına koşan asistanınız. \n· **Tam Kontrol**: AI özelliklerinden tutun, AirConnect bağlantı ayarlarına kadar tümünü kontrol edin (AI özellikleri için Gemini API anahtarı gerekitirir). \n· **AirConnect**: Air ekosisteminin (AirEcosystem) ilk ürünü olan AirConnect'i kullanan ilk ürünümüz AirDesktop, AirNote Android uygulaması ile Windows uygualması arasında ek sunucu gerektirmeden özel bağlantı ile birbirleri arasında senkron olabilir! \n\nŞimdi, İyi çalışmalar!";
            SaveNotes();
        }

        public void SaveNotes()
        {
            try { File.WriteAllText(_notesFilePath, JsonSerializer.Serialize(NoteList)); } catch { }
        }

        [RelayCommand]
        private void AddNewNote()
        {
            var newNote = new Note { Title = "Yeni Not", Content = "", LastModified = DateTime.Now };
            NoteList.Insert(0, newNote);
            ActiveNote = newNote;
            SaveNotes();
        }

        [RelayCommand]
        private void DeleteNote()
        {
            if (ActiveNote != null && NoteList.Contains(ActiveNote))
            {
                NoteList.Remove(ActiveNote);
                ActiveNote = NoteList.FirstOrDefault() ?? new Note { Title = "Not bulunamadı", Content = "" };
                SaveNotes();
            }
        }

        // ====================================================================
        // 8. KAI (YAPAY ZEKA) METOTLARI
        // ====================================================================
        private void LoadChatHistory()
        {
            try 
            {
                if (File.Exists(_chatFilePath))
                {
                    var loadedChats = JsonSerializer.Deserialize<ObservableCollection<ChatMessage>>(File.ReadAllText(_chatFilePath));
                    if (loadedChats != null && loadedChats.Count > 0) { KaiMessages = loadedChats; return; }
                }
            } catch { }
            InitializeKai();
        }

        public void InitializeKai()
        {
            if (KaiMessages.Count == 0)
            {
                KaiMessages.Add(new ChatMessage { Role = "Kai", Text = "Merhaba Heisenberg. Ben Kai. Notlarını düzenlemek veya beyin fırtınası yapmak için buradayım. Sana nasıl yardım edebilirim?" });
                SaveChatHistory();
            }
        }

        public void SaveChatHistory()
        {
            try { File.WriteAllText(_chatFilePath, JsonSerializer.Serialize(KaiMessages)); } catch { }
        }

        [RelayCommand]
        private void ClearChatHistory()
        {
            KaiMessages.Clear();
            if (File.Exists(_chatFilePath)) File.Delete(_chatFilePath);
            InitializeKai();
        }

        [RelayCommand]
        private async Task SendMinimalAi()
        {
            if (string.IsNullOrWhiteSpace(MinimalAiInput) || ActiveNote == null) return;

            string prompt = MinimalAiInput;
            MinimalAiInput = string.Empty;
            IsMinimalAiOpen = false;

            string originalContent = ActiveNote.Content;
            ActiveNote.Content = "✨ Kai metni düzenliyor, lütfen bekle...\n\n" + originalContent;

            string systemPrompt = "Sen profesyonel bir metin düzenleme asistanısın. Kullanıcının verdiği metni, yine kullanıcının isteğine göre düzenle. SADECE DÜZENLENMİŞ METNİ ÇIKTI OLARAK VER. Başka hiçbir açıklama, selamlama veya markdown formatı (```) kullanma.";
            
            var history = new List<ChatMessage> { new ChatMessage { Role = "User", Text = $"TALİMAT: {prompt}\n\nDÜZENLENECEK METİN:\n{originalContent}" } };
            string response = await _aiService.GetChatResponseAsync(history, systemPrompt);

            _dispatcherQueue?.TryEnqueue(() => {
                if (response.StartsWith("API Hatası") || response.StartsWith("Ağ Bağlantı")) ActiveNote.Content = originalContent; 
                else { ActiveNote.Content = response; ActiveNote.LastModified = DateTime.Now; SaveNotes(); }
            });
        }

        [RelayCommand]
        private async Task SendMessageToKaiAsync() 
        {
            if (string.IsNullOrWhiteSpace(UserMessageInput)) return;
            if (string.IsNullOrWhiteSpace(GeminiApiKey))
            {
                KaiMessages.Add(new ChatMessage { Role = "Kai", Text = "API Anahtarı eksik. Lütfen Ayarlar'dan girin." });
                return;
            }

            KaiMessages.Add(new ChatMessage { Role = "User", Text = UserMessageInput });
            SaveChatHistory();

            UserMessageInput = string.Empty;
            var typingMessage = new ChatMessage { Role = "Kai", Text = "", IsLoading = true };
            KaiMessages.Add(typingMessage);

            var historyToSend = KaiMessages.Where(m => m != typingMessage).ToList();
            
            string agentPersona = SelectedAiAgent switch {
                "Creative Mind" => "Sen yaratıcı bir stratejist ve ilham perisisin. Alışılmışın dışına çık ve canlı açıklamalar yap.",
                "Academic Researcher" => "Sen akademik bir araştırma asistanısın. Mantıklı, gerçeğe dayalı ve yapılandırılmış analizler sun.",
                "Professional Strategist" => "Sen iş dünyası strateji uzmanısın. Net, hedefe yönelik ve profesyonel bir dil kullan.",
                "Student" => "Sen uzman bir eğitmensin. Karmaşık konuları basit (ELI5) bir şekilde açıkla.",
                _ => "Sen AirDesktop uygulamasının yetkili asistanısın. Kısa, öz ve yardımsever ol."
            };

            string noteContext = "Mevcut Notlarım:\n";
            foreach (var note in NoteList) noteContext += $"- BAŞLIK: {note.Title} | KLASÖR: {note.FolderName} | İÇERİK ÖZETİ: {(note.Content.Length > 100 ? note.Content.Substring(0, 100) : note.Content)}...\n";

            string systemPrompt = $@"{agentPersona}
Sen AirDesktop'ın tam yetkili AI asistanısın.
Kullanıcının isteğini analiz et ve SADECE aşağıdaki JSON şemasına uygun bir çıktı ver.
ŞEMA:
{{
  ""thought"": ""Düşüncen"",
  ""response_message"": ""Kullanıcıya gösterilecek cevap"",
  ""actions"": [
    {{ ""action_type"": ""CREATE veya UPDATE veya DELETE veya FOLDER"", ""title"": ""Başlık"", ""content"": ""İçerik"", ""folder_name"": ""Klasör"" }}
  ]
}}
{noteContext}";

            string responseText = await _aiService.GetChatResponseAsync(historyToSend, systemPrompt);
            string finalDisplayMessage = ProcessJsonActionPlan(responseText);

            KaiMessages.Remove(typingMessage);
            KaiMessages.Add(new ChatMessage { Role = "Kai", Text = finalDisplayMessage });
            SaveChatHistory();
        }

        private string ProcessJsonActionPlan(string jsonResponse)
        {
            try
            {
                string cleanJson = jsonResponse.Replace("```json", "").Replace("```", "").Trim();
                var actionPlan = JsonSerializer.Deserialize<AiActionPlan>(cleanJson);
                
                if (actionPlan?.actions != null)
                {
                    _dispatcherQueue?.TryEnqueue(() => 
                    {
                        foreach (var command in actionPlan.actions)
                        {
                            switch (command.action_type.ToUpper())
                            {
                                case "CREATE":
                                    var newNote = new Note { Title = command.title, Content = command.content ?? "", FolderName = command.folder_name ?? "Tüm Notlar", LastModified = DateTime.Now };
                                    NoteList.Insert(0, newNote);
                                    ActiveNote = newNote;
                                    break;
                                case "UPDATE":
                                    var noteToUpdate = NoteList.FirstOrDefault(n => n.Title.Equals(command.title, StringComparison.OrdinalIgnoreCase));
                                    if (noteToUpdate != null) { noteToUpdate.Content = command.content; noteToUpdate.LastModified = DateTime.Now; }
                                    break;
                                case "DELETE":
                                    var noteToDelete = NoteList.FirstOrDefault(n => n.Title.Equals(command.title, StringComparison.OrdinalIgnoreCase));
                                    if (noteToDelete != null) { NoteList.Remove(noteToDelete); ActiveNote = NoteList.FirstOrDefault() ?? new Note { Title = "Not bulunamadı", Content = "" }; }
                                    break;
                                case "FOLDER":
                                    var noteToMove = NoteList.FirstOrDefault(n => n.Title.Equals(command.title, StringComparison.OrdinalIgnoreCase));
                                    if (noteToMove != null && !string.IsNullOrEmpty(command.folder_name)) noteToMove.FolderName = command.folder_name;
                                    break;
                            }
                        }
                        SaveNotes();
                    });
                }
                return actionPlan?.response_message ?? "Seni anladım ama eylem planını çıkaramadım.";
            }
            catch { return jsonResponse; }
        }
    }
}