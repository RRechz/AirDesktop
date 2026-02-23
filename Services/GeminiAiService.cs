using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AirDesktop.Models;

namespace AirDesktop.Services
{
    public class GeminiAiService : IAiService
    {
        private readonly string _apiKey;
        private readonly string _modelName; 
        private readonly HttpClient _httpClient;
        
        public string ServiceName => $"Google {_modelName}"; 

        // SADECE Ayarlardan gelen anahtarı ve modeli kullanır
        public GeminiAiService(string apiKey, string modelName = "gemini-2.5-flash")
        {
            _apiKey = apiKey;
            _modelName = string.IsNullOrWhiteSpace(modelName) ? "gemini-2.5-flash" : modelName;
            _httpClient = new HttpClient();
        }

        public async Task<string> GetChatResponseAsync(List<ChatMessage> chatHistory, string systemPrompt = "")
        {
            if (string.IsNullOrWhiteSpace(_apiKey)) 
                return "API Anahtarı eksik veya hatalı. Lütfen Ayarlar sayfasından Gemini API anahtarınızı girin.";

            string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelName}:generateContent?key={_apiKey}";

            try
            {
                var contents = chatHistory.Select(msg => new 
                {
                    role = msg.IsKai ? "model" : "user",
                    parts = new[] { new { text = msg.Text } }
                }).ToList();

                // YENİ: Kai'ye gizli sistem yönergesini (Notların listesini ve yetkilerini) yolluyoruz
                object requestBody;
                if (!string.IsNullOrWhiteSpace(systemPrompt))
                {
                    requestBody = new { 
                        system_instruction = new { parts = new[] { new { text = systemPrompt } } },
                        contents = contents 
                    };
                }
                else
                {
                    requestBody = new { contents = contents };
                }

                string jsonPayload = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(endpoint, content);
                string responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    using JsonDocument doc = JsonDocument.Parse(responseString);
                    var textResponse = doc.RootElement
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text").GetString();

                    return textResponse?.Trim() ?? "Üzgünüm, boş bir yanıt aldım.";
                }
                else
                {
                    return $"API Hatası (Kod: {response.StatusCode}). Sistem mesajı: {responseString}";
                }
            }
            catch (Exception ex)
            {
                return $"Ağ Bağlantı Hatası: {ex.Message}";
            }
        }
    }
}