using System.Threading.Tasks;
using LLMChatbot.Models;

namespace LLMChatbot.Services
{
    /// <summary>
    /// Servis katmanı arayüzü: LLM servisi sözleşmesi
    /// </summary>
    public interface ILLMService
    {
        /// <summary>
        /// LLM'e mesaj gönder ve yanıt al
        /// </summary>
        Task<string> SendMessageAsync(ChatSession session, string userMessage);

        /// <summary>
        /// API anahtarını ayarla
        /// </summary>
        void SetApiKey(string apiKey);

        /// <summary>
        /// Bağlantı durumunu kontrol et
        /// </summary>
        bool IsConfigured();
    }
}
