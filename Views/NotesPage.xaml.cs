using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace AirDesktop.Views
{
    public sealed partial class NotesPage : Page
    {
        // Ağ tıkanmasını engelleyen sönümleme sayacı (Live Notes için)
        private DispatcherTimer _typingTimer;

        public NotesPage()
        {
            this.InitializeComponent();

            this.DataContext = App.GlobalViewModel;
            
            _typingTimer = new DispatcherTimer();
            _typingTimer.Interval = TimeSpan.FromMilliseconds(300); // 300ms gecikme
            _typingTimer.Tick += TypingTimer_Tick;
        }

        private void Editor_LostFocus(object sender, RoutedEventArgs e)
        {
            App.GlobalViewModel.SaveNotes();
        }

        // ================= HEM @ RADARI HEM DE CANLI YAYIN TETİKLEYİCİSİ =================
        private async void Editor_TextChanged(object sender, TextChangedEventArgs e)
        {
            var tb = sender as TextBox;
            if (tb == null) return;

            // 1. CANLI YAYIN (LIVE NOTES) SAYACINI SIFIRLA
            // Kullanıcı yazmaya devam ettiği sürece sayacı başa sararız ki ağ tıkanmasın
            _typingTimer.Stop();
            _typingTimer.Start();

            // 2. MİNİMAL AI (@) RADARI
            if (string.IsNullOrEmpty(tb.Text)) return;
            
            int cursor = tb.SelectionStart;
            
            // Eğer imlecin hemen solundaki karakter '@' ise (Cümlenin neresinde olursa olsun yakalar)
            if (cursor > 0 && cursor <= tb.Text.Length && tb.Text[cursor - 1] == '@')
            {
                // '@' işaretini metinden sessizce sil
                tb.Text = tb.Text.Remove(cursor - 1, 1);
                tb.SelectionStart = cursor - 1; // İmleci kaydırmadan eski yerine koy
                
                // Minimal AI kapalıysa aç
                if (!App.GlobalViewModel.IsMinimalAiOpen)
                {
                    App.GlobalViewModel.ToggleMinimalAiCommand.Execute(null);
                }

                // Arayüzün çubuğu ekrana çizebilmesi için mili-saniyelik bir süre bekle (SİHİR BURADA)
                await Task.Delay(50);
                
                // Fareye gerek kalmadan imleci anında Kai'nin arama kutusuna fırlat
                KaiInputBox.Focus(FocusState.Programmatic);
            }
        }

        // ================= YENİ: CANLI YAYIN (LIVE NOTES) MOTORU =================
        private void TypingTimer_Tick(object sender, object e)
        {
            _typingTimer.Stop(); // 300ms boyunca yeni harf girilmedi, sayacı durdur
            
            // Eğer telefon bağlıysa arka planda sessizce canlı yayını fırlat!
            if (App.GlobalViewModel.IsPhoneConnected && ContentEditor != null)
            {
                App.GlobalViewModel.SendLiveStreamToPhoneAsync(ContentEditor.Text);
            }
        }

        // ================= ÖNİZLEME MODU UYARILARI =================
        private void PreviewArea_Tapped(object sender, Microsoft.UI.Xaml.Input.TappedRoutedEventArgs e)
        {
            EditHintTip.IsOpen = true;
        }

        private void PreviewArea_KeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
        {
            EditHintTip.IsOpen = true;
        }

        // ================= MARKDOWN FORMATLAMA BUTONLARI =================
        private void BtnBold_Click(object sender, RoutedEventArgs e) => WrapSelection("**", "**");
        private void BtnItalic_Click(object sender, RoutedEventArgs e) => WrapSelection("*", "*");
        private void BtnCode_Click(object sender, RoutedEventArgs e) => WrapSelection("`", "`");
        private void BtnH1_Click(object sender, RoutedEventArgs e) => PrependToLine("# ");
        private void BtnH2_Click(object sender, RoutedEventArgs e) => PrependToLine("## ");
        private void BtnList_Click(object sender, RoutedEventArgs e) => PrependToLine("- ");

        private void WrapSelection(string prefix, string suffix)
        {
            if (ContentEditor == null) return;

            int start = ContentEditor.SelectionStart;
            int length = ContentEditor.SelectionLength;
            string selectedText = ContentEditor.SelectedText;

            ContentEditor.Text = ContentEditor.Text.Remove(start, length)
                                             .Insert(start, prefix + selectedText + suffix);
            
            ContentEditor.SelectionStart = length == 0 ? start + prefix.Length : start + prefix.Length + length + suffix.Length;
            ContentEditor.Focus(FocusState.Programmatic);
            
            App.GlobalViewModel.ActiveNote.Content = ContentEditor.Text; 
        }

        private void PrependToLine(string prefix)
        {
            if (ContentEditor == null) return;

            int start = ContentEditor.SelectionStart;
            int lineStart = ContentEditor.Text.LastIndexOf('\n', start == 0 ? 0 : start - 1) + 1;
            
            ContentEditor.Text = ContentEditor.Text.Insert(lineStart, prefix);
            ContentEditor.SelectionStart = start + prefix.Length;
            ContentEditor.Focus(FocusState.Programmatic);
            
            App.GlobalViewModel.ActiveNote.Content = ContentEditor.Text; 
        }

        // ================= ENTER TUŞU İLE KAI'YE İSTEK GÖNDERME =================
        private void KaiInputBox_KeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
        {
            // Kullanıcı Enter tuşuna bastıysa
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                e.Handled = true; // Windows'un o sinir bozucu "ding" sesini ve alt satıra inmesini engelle
                
                // Gönder komutunu tetikle
                if (App.GlobalViewModel.SendMinimalAiCommand.CanExecute(null))
                {
                    App.GlobalViewModel.SendMinimalAiCommand.Execute(null);
                }
            }
        }
    }
}