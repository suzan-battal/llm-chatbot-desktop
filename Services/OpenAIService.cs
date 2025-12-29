using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using LLMChatbot.Models;

namespace LLMChatbot.Services
{
    /// <summary>
    /// Servis katmanı: OpenAI API entegrasyonu
    /// </summary>
    public class OpenAIService : ILLMService
    {
        private string _apiKey;
        private readonly HttpClient _httpClient;
        private const string API_URL = "https://api.openai.com/v1/chat/completions";

        public OpenAIService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        public void SetApiKey(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
        }

        public bool IsConfigured()
        {
            return !string.IsNullOrEmpty(_apiKey);
        }

        public async Task<string> SendMessageAsync(ChatSession session, string userMessage)
        {
            if (!IsConfigured())
            {
                return "⚠️ Lütfen önce API anahtarınızı ayarlayın.";
            }

            try
            {
                // Kullanıcı mesajını ekle
                session.AddMessage("user", userMessage);

                // API isteği için mesajları hazırla
                var messages = new List<object>();
                foreach (var msg in session.Messages)
                {
                    messages.Add(new { role = msg.Role, content = msg.Content });
                }

                // Request body oluştur
                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    messages = messages,
                    temperature = 0.7,
                    max_tokens = 500
                };

                var jsonContent = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // API çağrısı
                var response = await _httpClient.PostAsync(API_URL, content);
                var responseContent = await response.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return $"❌ API Hatası: {response.StatusCode}";
                }

                // Yanıtı parse et
                using var doc = JsonDocument.Parse(responseContent);
                var assistantMessage = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                // Asistan mesajını ekle
                session.AddMessage("assistant", assistantMessage);

                return assistantMessage;
            }
            catch (HttpRequestException ex)
            {
                return $"🌐 Bağlantı Hatası: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"❌ Hata: {ex.Message}";
            }
        }
    }
}
