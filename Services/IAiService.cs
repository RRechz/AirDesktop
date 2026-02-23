using System.Collections.Generic;
using System.Threading.Tasks;
using AirDesktop.Models;

namespace AirDesktop.Services
{
    public interface IAiService
    {
        string ServiceName { get; }
        // YENİ: systemPrompt parametresi eklendi
        Task<string> GetChatResponseAsync(List<ChatMessage> chatHistory, string systemPrompt = "");
    }
}