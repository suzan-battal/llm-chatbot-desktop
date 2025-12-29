# LLM Chatbot Desktop Application

**AI-Powered Desktop Chat Application**

Modern bir masaüstü sohbet uygulaması. C# WinForms ve OpenAI API entegrasyonu ile geliştirilmiştir.

## 🎯 Özellikler

- 💬 Gerçek zamanlı LLM sohbeti
- 🔐 Güvenli API anahtarı yönetimi
- 📝 Sohbet geçmişi yönetimi
- 🎨 Modern ve temiz arayüz
- ⚡ Async/await ile performanslı işlem
- 🏗️ Temiz katmanlı mimari (Model-Service-UI)

## 🏗️ Mimari

### 1️⃣ Model Katmanı
- **ChatMessage.cs** - Tek bir mesajı temsil eder (role, content, timestamp)
- **ChatSession.cs** - Sohbet oturumunu ve geçmişini yönetir

### 2️⃣ Servis Katmanı
- **ILLMService.cs** - LLM servisi arayüzü
- **OpenAIService.cs** - OpenAI API entegrasyonu, HTTP istekleri, JSON parsing

### 3️⃣ UI Katmanı
- **ChatForm.cs** - WinForms chat arayüzü

## 🔧 Kullanılan Teknolojiler

- C# .NET 6.0
- Windows Forms
- System.Net.Http (API calls)
- System.Text.Json (JSON processing)
- Async/Await pattern

## 🚀 Kurulum ve Kullanım

### Gereksinimler
- Visual Studio 2022 veya üzeri
- .NET 6.0 SDK
- OpenAI API anahtarı

### Adımlar

1. **Projeyi Visual Studio'da açın:**
   ```
   LLMChatbot.csproj
   ```

2. **Projeyi derleyin ve çalıştırın** (F5)

3. **API Anahtarını ayarlayın:**
   - "⚙️ API Ayarları" butonuna tıklayın
   - OpenAI API anahtarınızı girin

4. **Sohbet edin!**
   - Mesajınızı yazın ve Enter'a basın veya "Gönder" butonuna tıklayın

## 📝 API Anahtarı Nasıl Alınır?

1. https://platform.openai.com/ adresine gidin
2. Hesap oluşturun veya giriş yapın
3. "API Keys" bölümünden yeni bir anahtar oluşturun
4. Anahtarı kopyalayın ve uygulamaya girin

## 🎨 Ekran Görüntüsü

Uygulama modern, karanlık temalı bir arayüze sahiptir:
- Sohbet geçmişi: Koyu arka plan üzerinde renkli mesajlar
- Kullanıcı mesajları: Yeşil
- AI yanıtları: Mavi
- Sistem mesajları: Sarı

## 📌 Notlar

- API anahtarınız güvenli bir şekilde bellekte tutulur (dosyaya kaydedilmez)
- Her sohbet oturumu bağımsızdır
- "Temizle" butonu ile geçmişi sıfırlayabilirsiniz
- Internet bağlantısı gereklidir

## 🔐 Güvenlik

⚠️ API anahtarınızı asla paylaşmayın veya public repository'lere yüklemeyin!

## 📚 Öğrenme Çıktıları

- REST API entegrasyonu
- Async/await kullanımı
- JSON serileştirme/deserileştirme
- Katmanlı mimari tasarımı
- WinForms UI geliştirme
- HTTP client kullanımı
