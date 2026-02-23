using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AirDesktop.Models;

namespace AirDesktop.Services
{
    public class TcpSyncService
    {
        // Veri transferi için kullanacağımız port (UDP'den farklı olmalı)
        private const int TcpPort = 4889; 
        private TcpListener? _tcpListener;
        private bool _isListening = false;

        // Yeni bir not geldiğinde arayüzü haberdar edecek olay (Event)
        public event Action<Note>? OnNoteReceived;

        public void StartServer()
        {
            if (_isListening) return;

            try
            {
                _tcpListener = new TcpListener(IPAddress.Any, TcpPort);
                _tcpListener.Start();
                _isListening = true;

                Debug.WriteLine($"[AirDesktop] TCP Sunucusu Başladı. Port: {TcpPort} üzerinden veri bekleniyor...");

                // Bağlantıları arka planda bekle
                Task.Run(ListenForClientsAsync);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AirDesktop] TCP Başlatma Hatası: {ex.Message}");
            }
        }

        private async Task ListenForClientsAsync()
        {
            while (_isListening)
            {
                try
                {
                    // Android cihaz (AirNote) bağlanana kadar burada bekler
                    using TcpClient client = await _tcpListener!.AcceptTcpClientAsync();
                    Debug.WriteLine($"[AirDesktop] Cihaz Bağlandı! (IP: {((IPEndPoint)client.Client.RemoteEndPoint!).Address})");

                    using NetworkStream stream = client.GetStream();
                    
                    // Gelen veriyi okuma (1 MB'a kadar destekli buffer)
                    byte[] buffer = new byte[1024 * 1024]; 
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    
                    if (bytesRead > 0)
                    {
                        string jsonPayload = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Debug.WriteLine($"[AirDesktop] Gelen Veri: {jsonPayload}");

                        // JSON verisini C# Note nesnesine dönüştür
                        Note? incomingNote = JsonSerializer.Deserialize<Note>(jsonPayload);
                        
                        if (incomingNote != null)
                        {
                            // Arayüze "Yeni not geldi!" diye haber ver
                            OnNoteReceived?.Invoke(incomingNote);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[AirDesktop] Veri Alma Hatası: {ex.Message}");
                }
            }
        }

        public void StopServer()
        {
            _isListening = false;
            _tcpListener?.Stop();
            Debug.WriteLine("[AirDesktop] TCP Sunucusu Durduruldu.");
        }
    }
}