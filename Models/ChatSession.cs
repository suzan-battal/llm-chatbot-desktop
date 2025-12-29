using System;
using System.Collections.Generic;

namespace LLMChatbot.Models
{
    /// <summary>
    /// Model katmanı: Sohbet oturumunu yönetir
    /// </summary>
    public class ChatSession
    {
        /// <summary>
        /// Tüm mesajlar
        /// </summary>
        public List<ChatMessage> Messages { get; set; }

        /// <summary>
        /// Oturum başlangıç zamanı
        /// </summary>
        public DateTime StartTime { get; set; }

        public ChatSession()
        {
            Messages = new List<ChatMessage>();
            StartTime = DateTime.Now;
        }

        /// <summary>
        /// Yeni mesaj ekle
        /// </summary>
        public void AddMessage(string role, string content)
        {
            Messages.Add(new ChatMessage(role, content));
        }

        /// <summary>
        /// Sohbeti temizle
        /// </summary>
        public void Clear()
        {
            Messages.Clear();
        }
    }
}
