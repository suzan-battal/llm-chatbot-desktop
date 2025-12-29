using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using LLMChatbot.Models;
using LLMChatbot.Services;

namespace LLMChatbot.UI
{
    /// <summary>
    /// UI Katmanı: Ana chat formu
    /// </summary>
    public partial class ChatForm : Form
    {
        private ChatSession _session;
        private ILLMService _llmService;

        // UI Controls
        private RichTextBox txtChatHistory;
        private TextBox txtInput;
        private Button btnSend;
        private Button btnClear;
        private Button btnSettings;
        private Label lblStatus;

        public ChatForm()
        {
            InitializeComponent();
            _session = new ChatSession();
            _llmService = new OpenAIService();
            UpdateStatus();
        }

        private void InitializeComponent()
        {
            this.Text = "LLM Chatbot - Desktop Application";
            this.Size = new Size(700, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Chat history (RichTextBox)
            txtChatHistory = new RichTextBox
            {
                Location = new Point(20, 20),
                Size = new Size(640, 400),
                ReadOnly = true,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Input textbox
            txtInput = new TextBox
            {
                Location = new Point(20, 440),
                Size = new Size(520, 30),
                Font = new Font("Segoe UI", 10f),
                Multiline = true
            };
            txtInput.KeyDown += TxtInput_KeyDown;

            // Send button
            btnSend = new Button
            {
                Text = "Gönder",
                Location = new Point(550, 440),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(99, 102, 241),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnSend.Click += BtnSend_Click;

            // Clear button
            btnClear = new Button
            {
                Text = "Temizle",
                Location = new Point(20, 480),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 9f)
            };
            btnClear.Click += BtnClear_Click;

            // Settings button
            btnSettings = new Button
            {
                Text = "⚙️ API Ayarları",
                Location = new Point(130, 480),
                Size = new Size(120, 30),
                Font = new Font("Segoe UI", 9f)
            };
            btnSettings.Click += BtnSettings_Click;

            // Status label
            lblStatus = new Label
            {
                Text = "Durum: API anahtarı ayarlanmamış",
                Location = new Point(260, 485),
                Size = new Size(400, 20),
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.Gray
            };

            // Add controls
            this.Controls.Add(txtChatHistory);
            this.Controls.Add(txtInput);
            this.Controls.Add(btnSend);
            this.Controls.Add(btnClear);
            this.Controls.Add(btnSettings);
            this.Controls.Add(lblStatus);

            // Welcome message
            AppendMessage("🤖 Sistem", "Merhaba! Ben LLM destekli chatbot'unuzum. Sohbete başlamak için API anahtarınızı ayarlayın.", Color.LightBlue);
        }

        private void TxtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                BtnSend_Click(sender, e);
            }
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            string userMessage = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(userMessage)) return;

            // Disable controls
            txtInput.Enabled = false;
            btnSend.Enabled = false;

            // Show user message
            AppendMessage("👤 Sen", userMessage, Color.LightGreen);
            txtInput.Clear();

            // Show loading
            AppendMessage("🤖 Asistan", "Düşünüyor...", Color.LightGray);

            // Get AI response
            string response = await _llmService.SendMessageAsync(_session, userMessage);

            // Remove loading message
            RemoveLastMessage();

            // Show AI response
            AppendMessage("🤖 Asistan", response, Color.LightBlue);

            // Re-enable controls
            txtInput.Enabled = true;
            btnSend.Enabled = true;
            txtInput.Focus();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            _session.Clear();
            txtChatHistory.Clear();
            AppendMessage("🤖 Sistem", "Sohbet geçmişi temizlendi.", Color.Yellow);
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            string apiKey = Microsoft.VisualBasic.Interaction.InputBox(
                "OpenAI API Anahtarınızı girin:",
                "API Ayarları",
                "",
                -1, -1);

            if (!string.IsNullOrEmpty(apiKey))
            {
                _llmService.SetApiKey(apiKey);
                UpdateStatus();
                AppendMessage("🤖 Sistem", "✅ API anahtarı ayarlandı. Artık sohbet edebilirsiniz!", Color.LightGreen);
            }
        }

        private void UpdateStatus()
        {
            if (_llmService.IsConfigured())
            {
                lblStatus.Text = "Durum: ✅ Hazır";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "Durum: ⚠️ API anahtarı gerekli";
                lblStatus.ForeColor = Color.Orange;
            }
        }

        private void AppendMessage(string sender, string message, Color color)
        {
            txtChatHistory.SelectionStart = txtChatHistory.TextLength;
            txtChatHistory.SelectionLength = 0;

            txtChatHistory.SelectionColor = color;
            txtChatHistory.SelectionFont = new Font("Segoe UI", 9f, FontStyle.Bold);
            txtChatHistory.AppendText($"{sender}\n");

            txtChatHistory.SelectionColor = Color.White;
            txtChatHistory.SelectionFont = new Font("Segoe UI", 9f);
            txtChatHistory.AppendText($"{message}\n\n");

            txtChatHistory.ScrollToCaret();
        }

        private void RemoveLastMessage()
        {
            // Simple implementation: just clear the "Düşünüyor..." text
            // In production, you'd track message positions
            string text = txtChatHistory.Text;
            int lastIndex = text.LastIndexOf("🤖 Asistan");
            if (lastIndex >= 0)
            {
                txtChatHistory.Text = text.Substring(0, lastIndex);
            }
        }
    }
}
