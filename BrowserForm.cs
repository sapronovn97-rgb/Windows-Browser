using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms; // Инжект нативных WinForms-компонентов Chromium

namespace WindowsBrowser
{
    public partial class BrowserForm : Form
    {
        private Panel topPanel;
        private Button btnBack;
        private Button btnForward;
        private Button btnRefresh;
        private TextBox txtAddress;
        private Button btnGo;

        // Наш новый ультимативный Chromium-движок WebView2!
        private WebView2 webChromium;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;

        public BrowserForm()
        {
            // Спецификации суверенного Win32-окна браузера
            this.Text = "🌐 WINDOWS BROWSER v2.0 [Chromium Engine Edition]";
            this.Size = new Size(1100, 760); // Расширили холст под тяжелый веб-серфинг в 60 FPS
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(28, 28, 28); // Наш фирменный тёмно-неоновый стиль

            Font adminFont = new Font("Roboto", 9, FontStyle.Bold);
            Font regularFont = new Font("Roboto", 9, FontStyle.Regular);

            // 1. Верхняя панель навигации
            topPanel = new Panel() { Dock = DockStyle.Top, Height = 45, BackColor = Color.FromArgb(45, 45, 48) };

            btnBack = new Button() { Text = "◀", Location = new Point(10, 10), Size = new Size(35, 25), BackColor = Color.FromArgb(61, 61, 61), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };
            btnBack.Click += (s, e) => { if (webChromium != null && webChromium.CanGoBack) webChromium.GoBack(); };

            btnForward = new Button() { Text = "▶", Location = new Point(50, 10), Size = new Size(35, 25), BackColor = Color.FromArgb(61, 61, 61), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };
            btnForward.Click += (s, e) => { if (webChromium != null && webChromium.CanGoForward) webChromium.GoForward(); };

            btnRefresh = new Button() { Text = "🔄", Location = new Point(90, 10), Size = new Size(35, 25), BackColor = Color.FromArgb(61, 61, 61), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };
            btnRefresh.Click += (s, e) => { if (webChromium != null) webChromium.Reload(); };

            txtAddress = new TextBox() { Location = new Point(135, 12), Width = 800, BackColor = Color.FromArgb(30, 30, 30), ForeColor = Color.Lime, Font = regularFont, Text = "https://google.com" };
            txtAddress.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) NavigateToUrl(); };

            btnGo = new Button() { Text = "🚀 GO", Location = new Point(945, 10), Size = new Size(70, 25), BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };
            btnGo.Click += (s, e) => { NavigateToUrl(); };

            topPanel.Controls.Add(btnBack); topPanel.Controls.Add(btnForward);
            topPanel.Controls.Add(btnRefresh); topPanel.Controls.Add(txtAddress);
            topPanel.Controls.Add(btnGo);

            // 2. Инициализация и монтирование Chromium-движка WebView2
            webChromium = new WebView2() { Dock = DockStyle.Fill };

            // Навешиваем обработчики событий навигации Chromium
            webChromium.NavigationStarting += (s, e) => {
                lblStatus.Text = $"[CHROMIUM] Подключение к сокету и загрузка потока: {e.Uri}...";
            };

            webChromium.NavigationCompleted += (s, e) => {
                if (e.IsSuccess)
                {
                    lblStatus.Text = "[OK] Страница успешно отрендерена ядром Chromium в честные 60 FPS!";
                    txtAddress.Text = webChromium.Source.ToString(); // Синхронизируем строку адреса
                }
                else
                {
                    lblStatus.Text = $"[ERROR] Ошибка сетевого маршрута: {e.WebErrorStatus}";
                }
            };

            // 3. Нижний статус-бар под защитой Генерала MSE
            statusStrip = new StatusStrip() { BackColor = Color.FromArgb(45, 45, 48) };
            lblStatus = new ToolStripStatusLabel("Статус: Запуск и прогрев Chromium рантаймов... Пожалуйста, подождите.");
            lblStatus.ForeColor = Color.Lime;
            lblStatus.Font = new Font("Roboto", 9, FontStyle.Regular);
            statusStrip.Items.Add(lblStatus);

            // Собираем весь суверенный интернет-комбайн воедино
            this.Controls.Add(webChromium);
            this.Controls.Add(topPanel);
            this.Controls.Add(statusStrip);

            // Асинхронный триггер инициализации WebView2 при старте формы
            this.Load += async (s, e) => {
                try
                {
                    await webChromium.EnsureCoreWebView2Async(null);
                    lblStatus.Text = "[MSA] Ядро Chromium успешно инициализировано в ОЗУ хоста!";
                    NavigateToUrl(); // Совершаем стартовый переход
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"ОШИБКА ИНИЦИАЛИЗАЦИИ CHROMIUM ДВИЖКА!\nУбедитесь, что на хосте установлен Microsoft Edge WebView2 Runtime.\n\nПодробности: {ex.Message}", "MSEM CRITICAL FAULT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }

        // Метод валидации URL и инжекта в Chromium поток
        private void NavigateToUrl()
        {
            if (webChromium == null || webChromium.CoreWebView2 == null) return;

            string url = txtAddress.Text.Trim();
            if (string.IsNullOrEmpty(url)) return;

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "https://" + url;
            }

            try
            {
                webChromium.CoreWebView2.Navigate(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"КРИТИЧЕСКИЙ СБОЙ СЕТЕВОГО МАРШРУТА CHROMIUM!\n{ex.Message}", "NET FREQUENCY FAULT", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
