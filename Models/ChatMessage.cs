using System;

namespace LLMChatbot.Models
{
    /// <summary>
    /// Model katmanı: Tek bir sohbet mesajını temsil eder
    /// </summary>
    public class ChatMessage
    {
        /// <summary>
        /// Mesaj rolü: "user" veya "assistant"
        /// </summary>
        public string Role { get; set; }

        /// <summary>
        /// Mesaj içeriği
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Mesaj zamanı
        /// </summary>
        public DateTime Timestamp { get; set; }

        public ChatMessage(string role, string content)
        {
            Role = role;
            Content = content;
            Timestamp = DateTime.Now;
        }
    }
}
