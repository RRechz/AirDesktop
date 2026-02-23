using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace AirDesktop.Services
{
    public class LocalNetworkService
    {
        private const int UdpPort = 4888; 
        private UdpClient? _udpListener;
        private bool _isListening = false;

        // YENİ: Cihaz bağlandığında MainViewModel'e güvenle haber verecek Event (Olay)
        public event Action<string> OnDeviceConnected;

        public void StartListening()
        {
            if (_isListening) return;

            _isListening = true;
            _udpListener = new UdpClient(UdpPort);
            
            Debug.WriteLine($"[AirDesktop] Ağ Dinleniyor... Port: {UdpPort}");

            Task.Run(async () =>
            {
                try
                {
                    while (_isListening)
                    {
                        var result = await _udpListener.ReceiveAsync();
                        string message = Encoding.UTF8.GetString(result.Buffer);
                        
                        Debug.WriteLine($"[AirDesktop] Sinyal alındı: {message} (IP: {result.RemoteEndPoint.Address})");

                        if (message == "AIRNOTE_DISCOVER")
                        {
                            SendDiscoveryResponse(result.RemoteEndPoint);

                            // YENİ: Event'i tetikleyip telefonun IP adresini güvenli bir yoldan beynimize yolluyoruz
                            OnDeviceConnected?.Invoke(result.RemoteEndPoint.Address.ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[AirDesktop] Ağ Hatası: {ex.Message}");
                }
            });
        }

        private void SendDiscoveryResponse(IPEndPoint clientEndpoint)
        {
            try
            {
                string responseMessage = "AIRDESKTOP_HERE";
                byte[] responseBytes = Encoding.UTF8.GetBytes(responseMessage);
                _udpListener?.Send(responseBytes, responseBytes.Length, clientEndpoint);
                Debug.WriteLine($"[AirDesktop] Cihaza yanıt gönderildi: {clientEndpoint.Address}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AirDesktop] Yanıt gönderme hatası: {ex.Message}");
            }
        }

        public void StopListening()
        {
            _isListening = false;
            _udpListener?.Close();
        }
    }
}