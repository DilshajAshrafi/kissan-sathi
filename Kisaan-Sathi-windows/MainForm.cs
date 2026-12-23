using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

namespace KisaanSathiNative
{
    public class MainForm : Form
    {
        private AppSettings _settings;
        private List<CropReminder> _reminders;
        private string _activePage = "home";
        private WeatherData _cachedWeather;
        private string _selectedAttachmentPath = "";

        private Panel _sidebar;
        private Panel _topBar;
        private Panel _contentHost;
        private Label _pageTitleLabel;
        private Button _langBtn;
        private Button _themeBtn;
        private NotifyIcon _trayIcon;
        private readonly Dictionary<string, Button> _navButtons = new Dictionary<string, Button>();
        private readonly List<Tuple<string, string>> _chatHistory = new List<Tuple<string, string>>();
        private readonly Dictionary<string, Image> _imageCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);

        // Theme palette
        private Color BgColor { get { return _settings.IsDarkMode ? Color.FromArgb(15, 25, 20) : Color.FromArgb(245, 243, 235); } }
        private Color SidebarColor { get { return _settings.IsDarkMode ? Color.FromArgb(11, 20, 16) : Color.FromArgb(18, 60, 46); } }
        private Color CardColor { get { return _settings.IsDarkMode ? Color.FromArgb(27, 43, 35) : Color.White; } }
        private Color CardAltColor { get { return _settings.IsDarkMode ? Color.FromArgb(34, 54, 44) : Color.FromArgb(234, 243, 232); } }
        private Color TopBarColor { get { return _settings.IsDarkMode ? Color.FromArgb(20, 34, 27) : Color.FromArgb(252, 252, 248); } }
        private Color InkColor { get { return _settings.IsDarkMode ? Color.FromArgb(226, 245, 234) : Color.FromArgb(18, 60, 46); } }
        private Color TextColor { get { return _settings.IsDarkMode ? Color.FromArgb(217, 230, 222) : Color.FromArgb(34, 52, 42); } }
        private Color MutedColor { get { return _settings.IsDarkMode ? Color.FromArgb(158, 178, 166) : Color.FromArgb(88, 106, 94); } }
        private Color BorderColor { get { return _settings.IsDarkMode ? Color.FromArgb(52, 78, 64) : Color.FromArgb(214, 226, 214); } }
        private Color AccentColor { get { return _settings.IsDarkMode ? Color.FromArgb(72, 178, 109) : Color.FromArgb(45, 122, 79); } }
        private Color GoldColor { get { return Color.FromArgb(226, 172, 62); } }

        private Font F(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font(_settings.IsHindi ? "Nirmala UI" : "Segoe UI", size, style);
        }

        private string T(string en, string hi) { return _settings.IsHindi ? hi : en; }

        public MainForm()
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            _settings = LocalStore.LoadSettings();
            _reminders = LocalStore.LoadReminders();

            Text = "Kisaan Sathi — Smart Farming Support";
            Size = new Size(1220, 780);
            MinimumSize = new Size(1020, 650);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            KeyPreview = true;
            KeyDown += HandleGlobalShortcuts;

            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }

            BuildShell();
            SetupTrayIcon();
            ApplyThemeChrome();
            ShowPage("home");
            ShowDueReminderBalloon();
        }

        private Image LoadEmbeddedImage(string fileName)
        {
            if (_imageCache.ContainsKey(fileName)) return _imageCache[fileName];
            try
            {
                var asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream(fileName))
                {
                    if (s != null)
                    {
                        var img = Image.FromStream(s);
                        _imageCache[fileName] = img;
                        return img;
                    }
                }
            }
            catch { }
            return null;
        }

        private void SetupTrayIcon()
        {
            _trayIcon = new NotifyIcon
            {
                Icon = this.Icon,
                Text = "Kisaan Sathi",
                Visible = true
            };
            var menu = new ContextMenuStrip();
            menu.Items.Add("Open Kisaan Sathi", null, (s, e) => { Show(); WindowState = FormWindowState.Normal; Activate(); });
            menu.Items.Add("Reminders", null, (s, e) => { Show(); WindowState = FormWindowState.Normal; Activate(); ShowPage("reminders"); });
            menu.Items.Add("-");
            menu.Items.Add("Exit", null, (s, e) => { _trayIcon.Visible = false; Close(); });
            _trayIcon.ContextMenuStrip = menu;
            _trayIcon.DoubleClick += (s, e) => { Show(); WindowState = FormWindowState.Normal; Activate(); };
            FormClosing += (s, e) => { if (_trayIcon != null) { _trayIcon.Visible = false; _trayIcon.Dispose(); } };
        }

        private void ShowDueReminderBalloon()
        {
            try
            {
                string today = DateTime.Today.ToString("yyyy-MM-dd");
                int due = 0;
                foreach (var r in _reminders)
                {
                    if (!r.IsDone && string.CompareOrdinal(r.DueDate, today) <= 0) due++;
                }
                if (due > 0 && _trayIcon != null)
                {
                    _trayIcon.ShowBalloonTip(
                        4000,
                        "Kisaan Sathi Reminders",
                        "You have " + due + " farm reminder(s) due today or overdue.",
                        ToolTipIcon.Info
                    );
                }
            }
            catch { }
        }

        private void BuildShell()
        {
            _sidebar = new Panel { Dock = DockStyle.Left, Width = 232, Padding = new Padding(0, 14, 0, 14) };

            var brandPanel = new Panel { Dock = DockStyle.Top, Height = 72, Padding = new Padding(16, 8, 12, 8) };
            var logoBox = new PictureBox
            {
                Size = new Size(44, 44),
                Location = new Point(16, 12),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = LoadEmbeddedImage("kisaan-sathi-icon.jpeg")
            };
            var brandTitle = new Label { 
                Name = "brandTitle",
                Text = "KISAAN SATHI",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(68, 14),
                AutoSize = true
            };
            var brandSub = new Label { UseMnemonic = false, 
                Name = "brandSub",
                Text = "Windows Desktop App",
                Font = new Font("Segoe UI", 8.2f),
                ForeColor = Color.FromArgb(182, 224, 198),
                Location = new Point(69, 36),
                AutoSize = true
            };
            brandPanel.Controls.Add(logoBox);
            brandPanel.Controls.Add(brandTitle);
            brandPanel.Controls.Add(brandSub);

            var navHost = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(10, 8, 10, 8)
            };

            string[,] items = new string[,]
            {
                { "home", "🏠  Dashboard", "🏠  डैशबोर्ड" },
                { "crops", "🌱  Crop Guides", "🌱  फसल गाइड" },
                { "irrigation", "💧  Irrigation", "💧  सिंचाई योजना" },
                { "pests", "🧪  Soil & Pests", "🧪  मिट्टी और कीट" },
                { "weather", "🌦  Live Weather", "🌦  स्थानीय मौसम" },
                { "schemes", "📄  Schemes", "📄  सरकारी योजनाएं" },
                { "reminders", "⏰  Reminders", "⏰  रिमाइंडर" },
                { "ai", "🤖  AI Assistant", "🤖  AI सहायक" },
                { "support", "📞  Support & Team", "📞  सहायता और टीम" }
            };

            for (int i = 0; i < items.GetLength(0); i++)
            {
                string key = items[i, 0];
                string en = items[i, 1];
                string hi = items[i, 2];
                var btn = new Button
                {
                    Width = 210,
                    Height = 42,
                    Text = T(en, hi),
                    Tag = new string[] { key, en, hi },
                    TextAlign = ContentAlignment.MiddleLeft,
                    UseMnemonic = false,
                    Padding = new Padding(12, 0, 0, 0),
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(0, 2, 0, 2),
                    Cursor = Cursors.Hand,
                    Font = F(9.8f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(224, 240, 230),
                    BackColor = Color.Transparent
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(32, 92, 68);
                btn.Click += (s, e) => ShowPage(key);
                _navButtons[key] = btn;
                navHost.Controls.Add(btn);
            }

            var sidebarFooter = new Label { 
                Dock = DockStyle.Bottom,
                Height = 44,
                Text = "  Helpline: +91 80813 92456\n  Group 11 IDT · v1.0",
                ForeColor = Color.FromArgb(168, 206, 184),
                Font = new Font("Segoe UI", 8f),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _sidebar.Controls.Add(navHost);
            _sidebar.Controls.Add(brandPanel);
            _sidebar.Controls.Add(sidebarFooter);

            // Top header bar
            _topBar = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(24, 0, 20, 0) };
            _pageTitleLabel = new Label
            {
                Text = "Dashboard",
                UseMnemonic = false,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = F(15.5f, FontStyle.Bold),
                Padding = new Padding(0, 15, 0, 0)
            };

            var rightControls = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Width = 280,
                Padding = new Padding(0, 12, 0, 0)
            };

            _themeBtn = MakePillButton(_settings.IsDarkMode ? "☀  Light" : "🌙  Dark", 108);
            _themeBtn.Click += (s, e) =>
            {
                _settings.IsDarkMode = !_settings.IsDarkMode;
                LocalStore.SaveSettings(_settings);
                ApplyThemeChrome();
                ShowPage(_activePage);
            };

            _langBtn = MakePillButton(_settings.IsHindi ? "English" : "हिंदी", 96);
            _langBtn.Click += (s, e) =>
            {
                _settings.IsHindi = !_settings.IsHindi;
                LocalStore.SaveSettings(_settings);
                ApplyThemeChrome();
                ShowPage(_activePage);
            };

            rightControls.Controls.Add(_themeBtn);
            rightControls.Controls.Add(_langBtn);

            _topBar.Controls.Add(_pageTitleLabel);
            _topBar.Controls.Add(rightControls);

            _contentHost = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(24, 18, 24, 24) };

            Controls.Add(_contentHost);
            Controls.Add(_topBar);
            Controls.Add(_sidebar);
        }

        private Button MakePillButton(string text, int width)
        {
            var b = new Button
            {
                Text = text,
                Width = width,
                Height = 34,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(8, 0, 0, 0),
                Font = F(9.2f, FontStyle.Bold)
            };
            b.FlatAppearance.BorderSize = 1;
            return b;
        }

        private Button MakeActionButton(string text, Color bg, Color fg, int width = 160, int height = 38)
        {
            var b = new Button
            {
                Text = text,
                Width = width,
                Height = height,
                BackColor = bg,
                ForeColor = fg,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = F(9.4f, FontStyle.Bold)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void HandleGlobalShortcuts(object sender, KeyEventArgs e)
        {
            if (!e.Control) return;
            if (e.KeyCode == Keys.D) { e.SuppressKeyPress = true; _themeBtn.PerformClick(); return; }
            if (e.KeyCode == Keys.L) { e.SuppressKeyPress = true; _langBtn.PerformClick(); return; }
            string[] pages = { "home", "crops", "irrigation", "pests", "weather", "schemes", "reminders", "ai", "support" };
            int digit = (int)e.KeyCode - (int)Keys.D1;
            if (digit >= 0 && digit < pages.Length)
            {
                e.SuppressKeyPress = true;
                ShowPage(pages[digit]);
            }
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            if (rect.Width < d || rect.Height < d)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private Panel MakeCard(int padding = 18, Color? overrideBg = null, int radius = 14)
        {
            Color fill = overrideBg.HasValue ? overrideBg.Value : CardColor;
            var p = new Panel
            {
                BackColor = Color.Transparent,
                Padding = new Padding(padding),
                Margin = new Padding(0, 0, 12, 12),
                Tag = fill
            };
            p.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
                using (var path = CreateRoundedPath(rect, radius))
                using (var br = new SolidBrush((Color)p.Tag))
                using (var pen = new Pen(BorderColor, 1))
                {
                    e.Graphics.FillPath(br, path);
                    e.Graphics.DrawPath(pen, path);
                }
            };
            return p;
        }

        private void ApplyThemeChrome()
        {
            BackColor = BgColor;
            _sidebar.BackColor = SidebarColor;
            _topBar.BackColor = TopBarColor;
            _contentHost.BackColor = BgColor;
            _pageTitleLabel.ForeColor = InkColor;
            _pageTitleLabel.Font = F(15.5f, FontStyle.Bold);

            _themeBtn.Text = _settings.IsDarkMode ? "☀  Light" : "🌙  Dark";
            _themeBtn.BackColor = CardAltColor;
            _themeBtn.ForeColor = InkColor;
            _themeBtn.FlatAppearance.BorderColor = BorderColor;

            _langBtn.Text = _settings.IsHindi ? "English" : "हिंदी";
            _langBtn.BackColor = _settings.IsDarkMode ? Color.FromArgb(62, 50, 26) : Color.FromArgb(255, 244, 214);
            _langBtn.ForeColor = _settings.IsDarkMode ? Color.FromArgb(245, 214, 138) : Color.FromArgb(112, 66, 20);
            _langBtn.FlatAppearance.BorderColor = BorderColor;

            foreach (var kv in _navButtons)
            {
                var meta = (string[])kv.Value.Tag;
                kv.Value.Text = T(meta[1], meta[2]);
                kv.Value.Font = F(9.8f, FontStyle.Bold);
                bool active = kv.Key == _activePage;
                kv.Value.BackColor = active ? Color.FromArgb(45, 122, 79) : SidebarColor;
                kv.Value.ForeColor = active ? Color.White : Color.FromArgb(214, 236, 222);
            }
        }

        public void ShowPage(string key)
        {
            _activePage = key;
            ApplyThemeChrome();
            _contentHost.SuspendLayout();
            _contentHost.Controls.Clear();

            switch (key)
            {
                case "home":
                    _pageTitleLabel.Text = T("Dashboard", "डैशबोर्ड");
                    BuildHomePage();
                    break;
                case "crops":
                    _pageTitleLabel.Text = T("Crop Guides", "फसल मार्गदर्शन");
                    BuildCropsPage();
                    break;
                case "irrigation":
                    _pageTitleLabel.Text = T("Irrigation Planner", "सिंचाई योजनाकार");
                    BuildIrrigationPage();
                    break;
                case "pests":
                    _pageTitleLabel.Text = T("Soil & Pest Care", "मिट्टी और कीट देखभाल");
                    BuildPestsPage();
                    break;
                case "weather":
                    _pageTitleLabel.Text = T("Live Farm Weather", "स्थानीय खेत मौसम");
                    BuildWeatherPage();
                    break;
                case "schemes":
                    _pageTitleLabel.Text = T("Government Schemes", "सरकारी योजनाएं");
                    BuildSchemesPage();
                    break;
                case "reminders":
                    _pageTitleLabel.Text = T("Crop Reminders & Notes", "फसल रिमाइंडर और नोट्स");
                    BuildRemindersPage();
                    break;
                case "ai":
                    _pageTitleLabel.Text = T("Agri AI Assistant", "कृषि AI सहायक");
                    BuildAiPage();
                    break;
                case "support":
                    _pageTitleLabel.Text = T("Support & Project Team", "सहायता और प्रोजेक्ट टीम");
                    BuildSupportPage();
                    break;
            }
            _contentHost.ResumeLayout(true);
        }

        // ==================== 1. HOME / DASHBOARD ====================
        private void BuildHomePage()
        {
            var stack = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            // Hero welcome banner (rounded Fluent-style card)
            var hero = new Panel
            {
                Width = 890,
                Height = 132,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 14),
                Padding = new Padding(24, 18, 24, 18)
            };
            hero.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, hero.Width - 1, hero.Height - 1);
                using (var path = CreateRoundedPath(rect, 18))
                using (var br = new LinearGradientBrush(rect, Color.FromArgb(18, 60, 46), Color.FromArgb(39, 108, 72), 18f))
                {
                    e.Graphics.FillPath(br, path);
                }
            };
            var heroIcon = new PictureBox
            {
                Size = new Size(70, 70),
                Location = new Point(26, 30),
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = LoadEmbeddedImage("kisaan-sathi-icon.jpeg")
            };
            var hTitle = new Label
            {
                Text = T("Welcome to Kisaan Sathi Desktop", "किसान साथी डेस्कटॉप में आपका स्वागत है"),
                UseMnemonic = false,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = F(17.5f, FontStyle.Bold),
                Location = new Point(114, 22),
                AutoSize = true
            };
            var hDesc = new Label
            {
                Text = T(
                    "Native Windows farming toolkit — crop guides, live weather, irrigation planner,\nsoil & pest care, offline reminders, government schemes, and expert support.",
                    "नेटिव विंडोज़ कृषि टूलकिट — फसल गाइड, लाइव मौसम, सिंचाई योजना,\nमिट्टी व कीट देखभाल, ऑफ़लाइन रिमाइंडर, सरकारी योजनाएं और विशेषज्ञ सहायता।"
                ),
                UseMnemonic = false,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(212, 236, 222),
                Font = F(9.5f),
                Location = new Point(116, 58),
                AutoSize = true
            };
            var ctaBtn = MakeActionButton(T("Open Live Weather →", "लाइव मौसम देखें →"), GoldColor, Color.FromArgb(24, 52, 38), 184, 34);
            ctaBtn.Location = new Point(682, 82);
            ctaBtn.Click += (s, e) => ShowPage("weather");
            hero.Controls.Add(heroIcon);
            hero.Controls.Add(hTitle);
            hero.Controls.Add(hDesc);
            hero.Controls.Add(ctaBtn);
            stack.Controls.Add(hero);

            // Stats row (4 tiles cleanly on 1 row)
            int pendingCount = 0;
            foreach (var r in _reminders) if (!r.IsDone) pendingCount++;
            var statsRow = new FlowLayoutPanel { Width = 906, Height = 82, WrapContents = false, Margin = new Padding(0, 0, 0, 8) };
            statsRow.Controls.Add(MakeStatTile("5", T("Crop Guides", "फसल गाइड"), AccentColor));
            statsRow.Controls.Add(MakeStatTile("5", T("Govt. Schemes", "सरकारी योजनाएं"), Color.FromArgb(35, 100, 140)));
            statsRow.Controls.Add(MakeStatTile(pendingCount.ToString(), T("Active Reminders", "सक्रिय रिमाइंडर"), Color.FromArgb(183, 121, 15)));
            statsRow.Controls.Add(MakeStatTile("5", T("Team Experts", "टीम विशेषज्ञ"), Color.FromArgb(92, 68, 128)));
            stack.Controls.Add(statsRow);

            // Quick actions grid
            var qLabel = new Label
            {
                Text = T("Quick Access   (Shortcuts: Ctrl+1 to Ctrl+9 · Ctrl+D Dark Mode · Ctrl+L Language)", "त्वरित पहुँच   (शॉर्टकट: Ctrl+1 से Ctrl+9 · Ctrl+D डार्क मोड · Ctrl+L भाषा)"),
                UseMnemonic = false,
                Font = F(10f, FontStyle.Bold),
                ForeColor = InkColor,
                AutoSize = true,
                Margin = new Padding(2, 4, 0, 8)
            };
            stack.Controls.Add(qLabel);

            var grid = new FlowLayoutPanel { Width = 906, Height = 236, Margin = new Padding(0, 0, 0, 6) };
            grid.Controls.Add(MakeQuickCard("🌱", T("Crop Guides", "फसल गाइड"), T("Wheat, Rice, Mustard, Cotton & Gram advice.", "गेहूं, धान, सरसों, कपास और चना मार्गदर्शन।"), "crops"));
            grid.Controls.Add(MakeQuickCard("💧", T("Irrigation Planner", "सिंचाई योजनाकार"), T("Estimate daily & per-irrigation water need.", "दैनिक और प्रति सिंचाई पानी का अनुमान।"), "irrigation"));
            grid.Controls.Add(MakeQuickCard("🧪", T("Soil & Pest Care", "मिट्टी और कीट"), T("Symptoms, organic remedies & precautions.", "लक्षण, जैविक उपाय और सावधानियां।"), "pests"));
            grid.Controls.Add(MakeQuickCard("📄", T("Schemes & Portals", "सरकारी योजनाएं"), T("PM-KISAN, PMFBY & official portals.", "PM-KISAN, PMFBY और आधिकारिक पोर्टल।"), "schemes"));
            grid.Controls.Add(MakeQuickCard("⏰", T("Offline Reminders", "ऑफ़लाइन रिमाइंडर"), T("Saved locally on your PC with tray alerts.", "आपके PC में सुरक्षित और ट्रे अलर्ट के साथ।"), "reminders"));
            grid.Controls.Add(MakeQuickCard("🤖", T("Agri AI Assistant", "AI सहायक"), T("Instant farm checklists & optional Gemini AI.", "तुरंत कृषि सुझाव और Gemini AI विकल्प।"), "ai"));
            stack.Controls.Add(grid);

            // Helpline card
            var helpCard = MakeCard(14, CardAltColor);
            helpCard.Width = 890;
            helpCard.Height = 64;
            helpCard.Margin = new Padding(0, 4, 0, 0);
            var hTxt = new Label
            {
                Text = T("Need Urgent Help?  Helpline: +91 80813 92456  (24/7 Support)", "तुरंत सहायता चाहिए?  हेल्पलाइन: +91 80813 92456  (24/7 सहायता)"),
                UseMnemonic = false,
                BackColor = Color.Transparent,
                Font = F(10.2f, FontStyle.Bold),
                ForeColor = InkColor,
                Location = new Point(18, 22),
                AutoSize = true
            };
            var waBtn = MakeActionButton("WhatsApp", AccentColor, Color.White, 120, 32);
            waBtn.Location = new Point(624, 16);
            waBtn.Click += (s, e) => OpenUrl("https://wa.me/918081392456?text=" + Uri.EscapeDataString("Hello Kisaan Sathi, I need farming support."));
            var copyBtn = MakeActionButton(T("Copy No.", "नंबर कॉपी"), CardColor, InkColor, 110, 32);
            copyBtn.Location = new Point(756, 16);
            copyBtn.Click += (s, e) => { Clipboard.SetText("+918081392456"); MessageBox.Show(T("Phone number copied!", "फोन नंबर कॉपी हो गया!"), "Kisaan Sathi"); };
            helpCard.Controls.Add(hTxt);
            helpCard.Controls.Add(waBtn);
            helpCard.Controls.Add(copyBtn);
            stack.Controls.Add(helpCard);

            _contentHost.Controls.Add(stack);
        }

        private Panel MakeStatTile(string num, string label, Color barColor)
        {
            var card = MakeCard(12);
            card.Width = 213;
            card.Height = 74;
            card.Margin = new Padding(0, 0, 12, 0);
            var bar = new Panel { Location = new Point(10, 14), Size = new Size(4, 46), BackColor = barColor };
            var nLbl = new Label { Text = num, UseMnemonic = false, BackColor = Color.Transparent, Font = F(19f, FontStyle.Bold), ForeColor = InkColor, Location = new Point(24, 10), AutoSize = true };
            var tLbl = new Label { Text = label, UseMnemonic = false, BackColor = Color.Transparent, Font = F(8.8f), ForeColor = MutedColor, Location = new Point(26, 44), AutoSize = true };
            card.Controls.Add(bar);
            card.Controls.Add(nLbl);
            card.Controls.Add(tLbl);
            return card;
        }

        private Panel MakeQuickCard(string emoji, string title, string desc, string pageKey)
        {
            var card = MakeCard(14);
            card.Width = 288;
            card.Height = 104;
            card.Margin = new Padding(0, 0, 12, 10);
            card.Cursor = Cursors.Hand;
            var ico = new Label { Text = emoji, BackColor = Color.Transparent, ForeColor = InkColor, Font = new Font("Segoe UI Emoji", 18f), Location = new Point(14, 10), AutoSize = true, Cursor = Cursors.Hand };
            var t = new Label { Text = title, UseMnemonic = false, BackColor = Color.Transparent, Font = F(10.5f, FontStyle.Bold), ForeColor = InkColor, Location = new Point(16, 46), AutoSize = true, Cursor = Cursors.Hand };
            var d = new Label { Text = desc, UseMnemonic = false, BackColor = Color.Transparent, Font = F(8.5f), ForeColor = MutedColor, Location = new Point(16, 68), Size = new Size(258, 32), Cursor = Cursors.Hand };
            EventHandler click = (s, e) => ShowPage(pageKey);
            EventHandler enter = (s, e) => { card.Tag = CardAltColor; card.Invalidate(); };
            EventHandler leave = (s, e) => { card.Tag = CardColor; card.Invalidate(); };
            foreach (Control ctrl in new Control[] { card, ico, t, d })
            {
                ctrl.Click += click;
                ctrl.MouseEnter += enter;
                ctrl.MouseLeave += leave;
            }
            card.Controls.Add(ico); card.Controls.Add(t); card.Controls.Add(d);
            return card;
        }

        // ==================== 2. CROP GUIDES ====================
        private void BuildCropsPage()
        {
            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var listBox = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = F(10.5f, FontStyle.Bold),
                BackColor = CardColor,
                ForeColor = InkColor,
                BorderStyle = BorderStyle.FixedSingle,
                ItemHeight = 40,
                DrawMode = DrawMode.OwnerDrawFixed
            };
            listBox.DrawItem += (s, e) =>
            {
                if (e.Index < 0) return;
                bool sel = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
                using (var br = new SolidBrush(sel ? AccentColor : CardColor)) e.Graphics.FillRectangle(br, e.Bounds);
                using (var br = new SolidBrush(sel ? Color.White : InkColor))
                {
                    e.Graphics.DrawString(listBox.Items[e.Index].ToString(), e.Font, br, e.Bounds.X + 12, e.Bounds.Y + 10);
                }
            };
            foreach (var c in KisaanData.Crops) listBox.Items.Add(T(c.NameEn, c.NameHi));

            var detailWrap = MakeCard(20);
            detailWrap.Dock = DockStyle.Fill;
            detailWrap.AutoScroll = true;
            detailWrap.Margin = new Padding(16, 0, 0, 0);

            var detailFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = CardColor
            };
            detailWrap.Controls.Add(detailFlow);

            Action<string, string> addInfoRow = (label, value) =>
            {
                var p = new Panel { Width = 610, Height = 44, BackColor = CardAltColor, Margin = new Padding(0, 0, 0, 8), Padding = new Padding(12, 6, 12, 6) };
                var l1 = new Label { Text = label.ToUpperInvariant(), UseMnemonic = false, Font = F(7.8f, FontStyle.Bold), ForeColor = AccentColor, Location = new Point(12, 5), AutoSize = true };
                var l2 = new Label { Text = value, UseMnemonic = false, Font = F(9.6f, FontStyle.Bold), ForeColor = TextColor, Location = new Point(12, 21), Size = new Size(584, 20) };
                p.Controls.Add(l1);
                p.Controls.Add(l2);
                detailFlow.Controls.Add(p);
            };

            Action<CropGuide> renderCrop = c =>
            {
                detailFlow.SuspendLayout();
                detailFlow.Controls.Clear();
                detailFlow.Controls.Add(new Label
                {
                    Text = T(c.NameEn, c.NameHi),
                    UseMnemonic = false,
                    Font = F(16f, FontStyle.Bold),
                    ForeColor = InkColor,
                    AutoSize = true,
                    Margin = new Padding(0, 0, 0, 12)
                });
                addInfoRow(T("Season", "मौसम"), T(c.SeasonEn, c.SeasonHi));
                addInfoRow(T("Ideal Soil", "उपयुक्त मिट्टी"), T(c.SoilEn, c.SoilHi));
                addInfoRow(T("Water Need", "पानी की ज़रूरत"), T(c.WaterEn, c.WaterHi));
                addInfoRow(T("Sowing Period", "बुवाई का समय"), T(c.SowingEn, c.SowingHi));
                addInfoRow(T("Spacing / Depth", "दूरी / गहराई"), T(c.SpacingEn, c.SpacingHi));

                detailFlow.Controls.Add(new Label
                {
                    Text = T("Key Field Tips", "मुख्य सुझाव"),
                    UseMnemonic = false,
                    Font = F(11f, FontStyle.Bold),
                    ForeColor = InkColor,
                    AutoSize = true,
                    Margin = new Padding(0, 10, 0, 4)
                });
                foreach (var tip in (_settings.IsHindi ? c.TipsHi : c.TipsEn))
                {
                    detailFlow.Controls.Add(new Label
                    {
                        Text = "  •  " + tip,
                        UseMnemonic = false,
                        Font = F(9.4f),
                        ForeColor = TextColor,
                        MaximumSize = new Size(600, 0),
                        AutoSize = true,
                        Margin = new Padding(0, 0, 0, 4)
                    });
                }

                detailFlow.Controls.Add(new Label
                {
                    Text = T("Common Diseases & Pests to Watch", "प्रमुख रोग और कीट"),
                    UseMnemonic = false,
                    Font = F(11f, FontStyle.Bold),
                    ForeColor = InkColor,
                    AutoSize = true,
                    Margin = new Padding(0, 10, 0, 4)
                });
                detailFlow.Controls.Add(new Label
                {
                    Text = "  " + string.Join("   ·   ", _settings.IsHindi ? c.DiseasesHi : c.DiseasesEn),
                    UseMnemonic = false,
                    Font = F(9.4f),
                    ForeColor = MutedColor,
                    MaximumSize = new Size(600, 0),
                    AutoSize = true
                });
                detailFlow.ResumeLayout(true);
            };

            listBox.SelectedIndexChanged += (s, e) => { if (listBox.SelectedIndex >= 0) renderCrop(KisaanData.Crops[listBox.SelectedIndex]); };
            listBox.SelectedIndex = 0;

            split.Controls.Add(listBox, 0, 0);
            split.Controls.Add(detailWrap, 1, 0);
            _contentHost.Controls.Add(split);
        }

        // ==================== 3. IRRIGATION PLANNER ====================
        private void BuildIrrigationPage()
        {
            var card = MakeCard(24);
            card.Width = 760;
            card.Height = 460;

            var lblCrop = MakeLabel(T("Select Crop", "फसल चुनें"), 24, 22, true);
            var cmbCrop = new ComboBox { Location = new Point(24, 48), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, Font = F(10f) };
            cmbCrop.Items.AddRange(new object[] { "Paddy / Rice", "Wheat", "Cotton", "Mustard", "Vegetables", "Chickpea / Gram", "Sugarcane" });
            cmbCrop.SelectedIndex = 1;

            var lblSoil = MakeLabel(T("Soil Type", "मिट्टी का प्रकार"), 270, 22, true);
            var cmbSoil = new ComboBox { Location = new Point(270, 48), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, Font = F(10f) };
            cmbSoil.Items.AddRange(new object[] { "Loam", "Clay", "Sandy" });
            cmbSoil.SelectedIndex = 0;

            var lblAcres = MakeLabel(T("Field Size (Acres)", "खेत का आकार (एकड़)"), 506, 22, true);
            var numAcres = new NumericUpDown
            {
                Location = new Point(506, 48),
                Width = 210,
                DecimalPlaces = 1,
                Minimum = 0.1m,
                Maximum = 500m,
                Increment = 0.5m,
                Value = 2.0m,
                Font = F(10f)
            };

            var lblMethod = MakeLabel(T("Irrigation Method", "सिंचाई का तरीका"), 24, 96, true);
            var cmbMethod = new ComboBox { Location = new Point(24, 122), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList, Font = F(10f) };
            cmbMethod.Items.AddRange(new object[] { "Flood / Surface (Baseline)", "Sprinkler (Saves ~35% water)", "Drip Irrigation (Saves ~50% water)" });
            cmbMethod.SelectedIndex = 2;

            var calcBtn = MakeActionButton(T("Calculate Water Plan", "पानी योजना की गणना करें"), AccentColor, Color.White, 220, 38);
            calcBtn.Location = new Point(496, 118);

            var resultPanel = MakeCard(18, CardAltColor);
            resultPanel.Location = new Point(24, 178);
            resultPanel.Size = new Size(692, 248);

            Action compute = () =>
            {
                string crop = cmbCrop.SelectedItem.ToString();
                string soil = cmbSoil.SelectedItem.ToString();
                double acres = (double)numAcres.Value;
                int methodIdx = cmbMethod.SelectedIndex;

                double depthMm = 45;
                int days = 14;
                if (crop.Contains("Rice")) { depthMm = 60; days = 3; }
                else if (crop.Contains("Cotton")) { depthMm = 40; days = 10; }
                else if (crop.Contains("Mustard")) { depthMm = 35; days = 20; }
                else if (crop.Contains("Sugarcane")) { depthMm = 65; days = 7; }
                else if (crop.Contains("Vegetables")) { depthMm = 25; days = 4; }
                else if (crop.Contains("Chickpea")) { depthMm = 30; days = 22; }

                double soilFactor = soil == "Sandy" ? 1.25 : (soil == "Clay" ? 0.85 : 1.0);
                double methodFactor = methodIdx == 2 ? 0.50 : (methodIdx == 1 ? 0.65 : 1.0);
                double perIrrigationL = acres * depthMm * 4047.0 * soilFactor * methodFactor;
                double baselineL = acres * depthMm * 4047.0 * soilFactor;
                double savedL = baselineL - perIrrigationL;
                double dailyAvgL = perIrrigationL / days;

                resultPanel.SuspendLayout();
                resultPanel.Controls.Clear();
                resultPanel.Controls.Add(new Label
                {
                    Text = T("Estimated Schedule — " + crop, "अनुमानित समय-सारणी — " + crop),
                    UseMnemonic = false,
                    Font = F(13f, FontStyle.Bold),
                    ForeColor = InkColor,
                    Location = new Point(18, 16),
                    AutoSize = true
                });
                resultPanel.Controls.Add(new Label
                {
                    Text = T("PER IRRIGATION", "प्रति सिंचाई पानी"),
                    UseMnemonic = false,
                    Font = F(7.8f, FontStyle.Bold),
                    ForeColor = MutedColor,
                    Location = new Point(20, 56),
                    AutoSize = true
                });
                resultPanel.Controls.Add(new Label { 
                    Text = string.Format("{0:N0} L", perIrrigationL),
                    UseMnemonic = false,
                    Font = F(20f, FontStyle.Bold),
                    ForeColor = AccentColor,
                    Location = new Point(18, 72),
                    AutoSize = true
                });
                resultPanel.Controls.Add(new Label
                {
                    Text = T("DAILY AVERAGE", "दैनिक औसत"),
                    UseMnemonic = false,
                    Font = F(7.8f, FontStyle.Bold),
                    ForeColor = MutedColor,
                    Location = new Point(265, 56),
                    AutoSize = true
                });
                resultPanel.Controls.Add(new Label { 
                    Text = string.Format("{0:N0} L/day", dailyAvgL),
                    UseMnemonic = false,
                    Font = F(20f, FontStyle.Bold),
                    ForeColor = InkColor,
                    Location = new Point(263, 72),
                    AutoSize = true
                });
                if (savedL > 0)
                {
                    resultPanel.Controls.Add(new Label
                    {
                        Text = T("SAVED VS FLOOD", "बचाया गया पानी"),
                        UseMnemonic = false,
                        Font = F(7.8f, FontStyle.Bold),
                        ForeColor = MutedColor,
                        Location = new Point(495, 56),
                        AutoSize = true
                    });
                    resultPanel.Controls.Add(new Label { 
                        Text = string.Format("{0:N0} L", savedL),
                        UseMnemonic = false,
                        Font = F(18f, FontStyle.Bold),
                        ForeColor = Color.FromArgb(35, 100, 140),
                        Location = new Point(493, 74),
                        AutoSize = true
                    });
                }
                resultPanel.Controls.Add(new Label { 
                    Text = string.Format(
                        T("Suggested Frequency: Every {0}-{1} days (check root-zone moisture first)\n\nAdjusted Depth: ~{2:N0} mm  ·  Soil: {3}  ·  Area: {4:0.0} acres\n\nSubsidy Tip: Under PMKSY (Per Drop More Crop), drip/sprinkler systems may qualify for 45-55% subsidy.",
                          "सुझाई गई आवृत्ति: हर {0}-{1} दिन में (पहले जड़-क्षेत्र की नमी जांचें)\n\nसमायोजित गहराई: ~{2:N0} mm  ·  मिट्टी: {3}  ·  क्षेत्र: {4:0.0} एकड़\n\nसब्सिडी जानकारी: PMKSY के तहत ड्रिप/स्प्रिंकलर पर 45-55% तक सब्सिडी मिल सकती है।"),
                        days, days + 2, depthMm * soilFactor * methodFactor, soil, acres
                    ),
                    UseMnemonic = false,
                    Font = F(9.4f),
                    ForeColor = TextColor,
                    Location = new Point(20, 128),
                    Size = new Size(650, 104)
                });
                resultPanel.ResumeLayout(true);
            };
            calcBtn.Click += (s, e) => compute();
            compute();

            card.Controls.AddRange(new Control[] { lblCrop, cmbCrop, lblSoil, cmbSoil, lblAcres, numAcres, lblMethod, cmbMethod, calcBtn, resultPanel });
            _contentHost.Controls.Add(card);
        }

        // ==================== 4. SOIL & PEST CARE ====================
        private void BuildPestsPage()
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 48 };
            var searchLbl = MakeLabel(T("Filter pests or crops:", "कीट या फसल खोजें:"), 0, 10, true);
            var searchBox = new TextBox { Location = new Point(170, 7), Width = 320, Font = F(10f) };
            top.Controls.Add(searchLbl);
            top.Controls.Add(searchBox);

            var list = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 12)
            };

            Action<string> render = q =>
            {
                list.SuspendLayout();
                list.Controls.Clear();
                string term = (q ?? "").Trim().ToLowerInvariant();
                foreach (var p in KisaanData.Pests)
                {
                    string hay = (p.CropEn + " " + p.CropHi + " " + p.NameEn + " " + p.NameHi + " " + p.SymptomsEn).ToLowerInvariant();
                    if (term.Length > 0 && !hay.Contains(term)) continue;

                    var c = MakeCard(16);
                    c.Width = 840;
                    c.Height = 148;
                    var title = new Label { 
                        Text = T(p.NameEn + "  ·  " + p.CropEn, p.NameHi + "  ·  " + p.CropHi),
                        Font = F(11.2f, FontStyle.Bold),
                        ForeColor = InkColor,
                        Location = new Point(16, 12),
                        AutoSize = true
                    };
                    var body = new Label { UseMnemonic = false, 
                        Text = T("Symptoms: ", "लक्षण: ") + T(p.SymptomsEn, p.SymptomsHi) + "\n" +
                               T("Safer Care: ", "सुरक्षित उपाय: ") + T(p.RemedyEn, p.RemedyHi) + "\n" +
                               T("Precaution: ", "सावधानी: ") + T(p.PrecautionEn, p.PrecautionHi),
                        Font = F(9.2f),
                        ForeColor = TextColor,
                        Location = new Point(16, 42),
                        Size = new Size(804, 92)
                    };
                    c.Controls.Add(title);
                    c.Controls.Add(body);
                    list.Controls.Add(c);
                }
                list.ResumeLayout(true);
            };
            searchBox.TextChanged += (s, e) => render(searchBox.Text);
            render("");

            _contentHost.Controls.Add(list);
            _contentHost.Controls.Add(top);
        }

        // ==================== 5. LIVE WEATHER ====================
        private void BuildWeatherPage()
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 50 };
            var cmb = new ComboBox { Location = new Point(0, 8), Width = 220, Font = F(10f) };
            cmb.Items.AddRange(KisaanData.Districts);
            cmb.Text = _settings.LastCity;

            var fetchBtn = MakeActionButton(T("Fetch Live Weather", "लाइव मौसम देखें"), AccentColor, Color.White, 170, 34);
            fetchBtn.Location = new Point(232, 7);

            var unitBtn = MakePillButton(_settings.UseFahrenheit ? "°F → °C" : "°C → °F", 96);
            unitBtn.Location = new Point(414, 7);

            var statusLbl = new Label {  Location = new Point(526, 14), AutoSize = true, Font = F(9f), ForeColor = MutedColor };
            top.Controls.AddRange(new Control[] { cmb, fetchBtn, unitBtn, statusLbl });

            var board = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 12, 0, 12)
            };

            Action<WeatherData> renderWeather = data =>
            {
                board.SuspendLayout();
                board.Controls.Clear();
                if (data == null)
                {
                    board.Controls.Add(MakeLabel(T("Click 'Fetch Live Weather' to load real 7-day forecast from Open-Meteo.", "Open-Meteo से 7-दिन का लाइव मौसम देखने के लिए 'लाइव मौसम देखें' दबाएं।"), 0, 0, false));
                    board.ResumeLayout(true);
                    return;
                }

                Func<double, string> fmtT = c => _settings.UseFahrenheit
                    ? string.Format("{0:0}°F", c * 9.0 / 5.0 + 32.0)
                    : string.Format("{0:0}°C", c);

                Color sprayBg = data.SprayStatus == "SAFE"
                    ? Color.FromArgb(34, 139, 76)
                    : (data.SprayStatus == "CAUTION" ? Color.FromArgb(204, 136, 18) : Color.FromArgb(182, 54, 42));

                var hero = MakeCard(22, CardAltColor);
                hero.Width = 840;
                hero.Height = 140;
                hero.Controls.Add(new Label { UseMnemonic = false,  Text = data.LocationLabel, Font = F(12.5f, FontStyle.Bold), ForeColor = InkColor, Location = new Point(22, 14), AutoSize = true });
                hero.Controls.Add(new Label {  Text = fmtT(data.TempC), Font = F(32f, FontStyle.Bold), ForeColor = InkColor, Location = new Point(20, 44), AutoSize = true });
                hero.Controls.Add(new Label { UseMnemonic = false,  Text = data.Condition + "  ·  " + T("Feels like ", "अनुभव ") + fmtT(data.FeelsLikeC), Font = F(10f), ForeColor = MutedColor, Location = new Point(155, 56), AutoSize = true });
                hero.Controls.Add(new Label {  Text = string.Format(T("Humidity: {0}%   ·   Wind: {1:0.0} km/h   ·   Rain: {2:0.0} mm   ·   Updated: {3}", "नमी: {0}%   ·   हवा: {1:0.0} km/h   ·   बारिश: {2:0.0} mm   ·   समय: {3}"), data.Humidity, data.WindKmh, data.PrecipMm, data.UpdatedAt), Font = F(9.2f), ForeColor = TextColor, Location = new Point(156, 86), AutoSize = true });

                var badge = new Label { UseMnemonic = false, 
                    Text = T("SPRAY: ", "छिड़काव: ") + data.SprayStatus,
                    BackColor = sprayBg,
                    ForeColor = Color.White,
                    Font = F(9.2f, FontStyle.Bold),
                    Location = new Point(660, 18),
                    Size = new Size(156, 32),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                hero.Controls.Add(badge);
                board.Controls.Add(hero);

                var fTitle = new Label {  Text = T("7-Day Forecast", "7-दिन का पूर्वानुमान"), Font = F(11.5f, FontStyle.Bold), ForeColor = InkColor, AutoSize = true, Margin = new Padding(2, 6, 0, 8) };
                board.Controls.Add(fTitle);

                var fRow = new FlowLayoutPanel { Width = 860, AutoSize = true };
                foreach (var d in data.Forecast)
                {
                    var dc = MakeCard(12);
                    dc.Width = 114;
                    dc.Height = 116;
                    dc.Margin = new Padding(0, 0, 8, 8);
                    dc.Controls.Add(new Label { UseMnemonic = false,  Text = d.DateLabel, Font = F(8.4f, FontStyle.Bold), ForeColor = InkColor, Location = new Point(8, 10), Size = new Size(98, 28) });
                    dc.Controls.Add(new Label {  Text = d.Condition, Font = F(8.2f), ForeColor = MutedColor, Location = new Point(8, 42), Size = new Size(98, 20) });
                    dc.Controls.Add(new Label { UseMnemonic = false,  Text = fmtT(d.MaxC) + " / " + fmtT(d.MinC), Font = F(9.2f, FontStyle.Bold), ForeColor = TextColor, Location = new Point(8, 66), Size = new Size(98, 22) });
                    dc.Controls.Add(new Label {  Text = T("Rain: ", "बारिश: ") + d.RainChance + "%", Font = F(8f), ForeColor = AccentColor, Location = new Point(8, 90), Size = new Size(98, 18) });
                    fRow.Controls.Add(dc);
                }
                board.Controls.Add(fRow);
                board.ResumeLayout(true);
            };

            Action loadAsync = () =>
            {
                string query = cmb.Text.Trim();
                if (query.Length < 2) return;
                _settings.LastCity = query;
                LocalStore.SaveSettings(_settings);
                fetchBtn.Enabled = false;
                statusLbl.Text = T("Updating weather…", "मौसम अपडेट हो रहा है…");
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    try
                    {
                        var data = WeatherClient.Fetch(query);
                        BeginInvoke((Action)(() =>
                        {
                            _cachedWeather = data;
                            statusLbl.Text = T("Live · Open-Meteo", "लाइव · Open-Meteo");
                            fetchBtn.Enabled = true;
                            renderWeather(data);
                        }));
                    }
                    catch (Exception ex)
                    {
                        BeginInvoke((Action)(() =>
                        {
                            statusLbl.Text = T("Offline / Error: ", "त्रुटि: ") + ex.Message;
                            fetchBtn.Enabled = true;
                        }));
                    }
                });
            };

            fetchBtn.Click += (s, e) => loadAsync();
            unitBtn.Click += (s, e) =>
            {
                _settings.UseFahrenheit = !_settings.UseFahrenheit;
                LocalStore.SaveSettings(_settings);
                unitBtn.Text = _settings.UseFahrenheit ? "°F → °C" : "°C → °F";
                renderWeather(_cachedWeather);
            };

            _contentHost.Controls.Add(board);
            _contentHost.Controls.Add(top);
            renderWeather(_cachedWeather);
            if (_cachedWeather == null) loadAsync();
        }

        // ==================== 6. GOVERNMENT SCHEMES ====================
        private void BuildSchemesPage()
        {
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 14)
            };

            foreach (var sc in KisaanData.Schemes)
            {
                var c = MakeCard(18);
                c.Width = 840;
                c.Height = 178;
                c.Controls.Add(new Label { UseMnemonic = false,  Text = T(sc.TitleEn, sc.TitleHi), Font = F(11.6f, FontStyle.Bold), ForeColor = InkColor, Location = new Point(18, 12), Size = new Size(650, 26) });
                c.Controls.Add(new Label {  Text = T(sc.MinistryEn, sc.MinistryHi), Font = F(8.6f), ForeColor = MutedColor, Location = new Point(18, 38), AutoSize = true });
                string docs = string.Join(", ", _settings.IsHindi ? sc.DocsHi : sc.DocsEn);
                c.Controls.Add(new Label { UseMnemonic = false, 
                    Text = T("Benefit: ", "लाभ: ") + T(sc.BenefitEn, sc.BenefitHi) + "\n" +
                           T("Documents: ", "दस्तावेज: ") + docs + "\n" +
                           T("How to Apply: ", "आवेदन: ") + T(sc.ApplyEn, sc.ApplyHi),
                    Font = F(9f),
                    ForeColor = TextColor,
                    Location = new Point(18, 64),
                    Size = new Size(800, 96)
                });
                string url = sc.PortalUrl;
                var openBtn = MakeActionButton(T("Open Official Portal ↗", "आधिकारिक पोर्टल खोलें ↗"), AccentColor, Color.White, 180, 32);
                openBtn.Location = new Point(640, 14);
                openBtn.Click += (s, e) => OpenUrl(url);
                c.Controls.Add(openBtn);
                flow.Controls.Add(c);
            }
            _contentHost.Controls.Add(flow);
        }

        // ==================== 7. OFFLINE REMINDERS ====================
        private void BuildRemindersPage()
        {
            var formCard = MakeCard(16);
            formCard.Dock = DockStyle.Top;
            formCard.Height = 126;

            var lblC = MakeLabel(T("Crop", "फसल"), 16, 14, true);
            var txtCrop = new TextBox { Location = new Point(16, 36), Width = 150, Font = F(9.8f), Text = "Wheat" };

            var lblT = MakeLabel(T("Task / Reminder", "कार्य / रिमाइंडर"), 182, 14, true);
            var txtTask = new TextBox { Location = new Point(182, 36), Width = 280, Font = F(9.8f) };

            var lblD = MakeLabel(T("Due Date", "तिथि"), 478, 14, true);
            var dtp = new DateTimePicker { Location = new Point(478, 36), Width = 150, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(3) };

            var addBtn = MakeActionButton(T("+ Add Reminder", "+ रिमाइंडर जोड़ें"), AccentColor, Color.White, 165, 34);
            addBtn.Location = new Point(646, 32);

            var lblN = MakeLabel(T("Notes (optional)", "नोट्स (वैकल्पिक)"), 16, 74, true);
            var txtNotes = new TextBox { Location = new Point(140, 72), Width = 670, Font = F(9.5f) };
            formCard.Controls.AddRange(new Control[] { lblC, txtCrop, lblT, txtTask, lblD, dtp, addBtn, lblN, txtNotes });

            var listPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 14, 0, 12)
            };

            Action renderList = null;
            renderList = () =>
            {
                listPanel.SuspendLayout();
                listPanel.Controls.Clear();
                if (_reminders.Count == 0)
                {
                    listPanel.Controls.Add(MakeLabel(T("No reminders saved yet. Add one above — saved offline on this PC.", "अभी कोई रिमाइंडर नहीं है। ऊपर से जोड़ें — यह इस PC पर ऑफ़लाइन सहेजा जाएगा।"), 4, 8, false));
                }
                foreach (var rem in new List<CropReminder>(_reminders))
                {
                    var item = rem;
                    var rc = MakeCard(14, item.IsDone ? CardAltColor : CardColor);
                    rc.Width = 830;
                    rc.Height = 76;
                    var chk = new CheckBox
                    {
                        Checked = item.IsDone,
                        Location = new Point(14, 24),
                        Width = 22
                    };
                    chk.CheckedChanged += (s, e) => { item.IsDone = chk.Checked; LocalStore.SaveReminders(_reminders); renderList(); };
                    var title = new Label { 
                        Text = item.Crop + " — " + item.Title + (item.IsDone ? "  ✓" : ""),
                        Font = F(10f, item.IsDone ? FontStyle.Strikeout : FontStyle.Bold),
                        ForeColor = item.IsDone ? MutedColor : InkColor,
                        Location = new Point(42, 12),
                        Size = new Size(640, 24)
                    };
                    var sub = new Label { UseMnemonic = false, 
                        Text = T("Due: ", "तिथि: ") + item.DueDate + (string.IsNullOrWhiteSpace(item.Notes) ? "" : "  ·  " + item.Notes),
                        Font = F(8.8f),
                        ForeColor = MutedColor,
                        Location = new Point(42, 40),
                        Size = new Size(640, 22)
                    };
                    var delBtn = MakeActionButton(T("Delete", "हटाएं"), Color.FromArgb(168, 56, 46), Color.White, 90, 30);
                    delBtn.Location = new Point(720, 22);
                    delBtn.Click += (s, e) => { _reminders.Remove(item); LocalStore.SaveReminders(_reminders); renderList(); };
                    rc.Controls.AddRange(new Control[] { chk, title, sub, delBtn });
                    listPanel.Controls.Add(rc);
                }
                listPanel.ResumeLayout(true);
            };

            addBtn.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTask.Text))
                {
                    MessageBox.Show(T("Please enter a task or reminder title.", "कृपया रिमाइंडर का नाम लिखें।"), "Kisaan Sathi");
                    return;
                }
                _reminders.Insert(0, new CropReminder
                {
                    Crop = string.IsNullOrWhiteSpace(txtCrop.Text) ? "General" : txtCrop.Text.Trim(),
                    Title = txtTask.Text.Trim(),
                    DueDate = dtp.Value.ToString("yyyy-MM-dd"),
                    Notes = txtNotes.Text.Trim()
                });
                LocalStore.SaveReminders(_reminders);
                txtTask.Clear();
                txtNotes.Clear();
                renderList();
            };

            _contentHost.Controls.Add(listPanel);
            _contentHost.Controls.Add(formCard);
            renderList();
        }

        // ==================== 8. AI ASSISTANT ====================
        private void BuildAiPage()
        {
            var chatLog = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = CardColor,
                ForeColor = TextColor,
                Font = F(10f)
            };

            Action renderHistory = () =>
            {
                chatLog.Clear();
                if (_chatHistory.Count == 0)
                {
                    bool liveKey = !string.IsNullOrWhiteSpace(AiClient.ResolveApiKey(_settings));
                    AppendHeading(chatLog, T("Kisaan Sathi AI Assistant", "किसान साथी AI सहायक"));
                    chatLog.AppendText(liveKey
                        ? T("Connected to live Gemini API (key stored safely on this PC only).\n\n", "लाइव Gemini AI से जुड़ा है (API कुंजी केवल इस PC में सुरक्षित है)।\n\n")
                        : T("Running in built-in offline FAQ mode. Click '⚙ AI Settings' below to connect your own Gemini API key locally (encrypted with Windows DPAPI).\n\n", "ऑफ़लाइन FAQ मोड सक्रिय है। अपनी Gemini API कुंजी सुरक्षित रूप से जोड़ने के लिए नीचे '⚙ AI Settings' दबाएं।\n\n"));
                }
                foreach (var msg in _chatHistory)
                {
                    chatLog.SelectionFont = F(9.8f, FontStyle.Bold);
                    chatLog.SelectionColor = msg.Item1 == "user" ? AccentColor : InkColor;
                    chatLog.AppendText((msg.Item1 == "user" ? T("You: ", "आप: ") : "Kisaan Sathi AI: ") + "\n");
                    chatLog.SelectionFont = F(9.8f);
                    chatLog.SelectionColor = TextColor;
                    chatLog.AppendText(msg.Item2 + "\n\n");
                }
                chatLog.SelectionStart = chatLog.TextLength;
                chatLog.ScrollToCaret();
            };

            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 92, Padding = new Padding(0, 10, 0, 0) };
            var chips = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36 };
            var input = new TextBox { Location = new Point(0, 44), Width = 620, Font = F(10.5f) };
            var sendBtn = MakeActionButton(T("Send", "भेजें"), AccentColor, Color.White, 92, 34);
            sendBtn.Location = new Point(558, 42);
            var clearBtn = MakeActionButton(T("Clear", "साफ़"), CardAltColor, InkColor, 76, 34);
            clearBtn.Location = new Point(658, 42);
            var settingsBtn = MakeActionButton(T("⚙ AI Settings", "⚙ AI सेटिंग्स"), Color.FromArgb(35, 100, 140), Color.White, 122, 34);
            settingsBtn.Location = new Point(742, 42);
            input.Width = 546;
            settingsBtn.Click += (s, e) => { ShowAiSettingsDialog(); renderHistory(); };

            Action<string> send = q =>
            {
                string trimmed = (q ?? "").Trim();
                if (trimmed.Length == 0 || !sendBtn.Enabled) return;
                input.Clear();
                _chatHistory.Add(Tuple.Create("user", trimmed));
                renderHistory();
                sendBtn.Enabled = false;
                sendBtn.Text = "…";
                bool hi = _settings.IsHindi;
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    string reply;
                    try { reply = AiClient.Ask(trimmed, hi, _settings); }
                    catch (Exception ex) { reply = "Could not reach Gemini AI: " + ex.Message; }
                    BeginInvoke((Action)(() =>
                    {
                        _chatHistory.Add(Tuple.Create("ai", reply));
                        sendBtn.Enabled = true;
                        sendBtn.Text = T("Send", "भेजें");
                        renderHistory();
                    }));
                });
            };

            foreach (var sug in new[] {
                T("How to improve soil health?", "मिट्टी स्वास्थ्य कैसे सुधारें?"),
                T("Irrigation planning tips", "सिंचाई योजना सुझाव"),
                T("Government schemes", "सरकारी योजनाएं")
            })
            {
                string q = sug;
                var b = MakePillButton(q, 210);
                b.Height = 28;
                b.BackColor = CardAltColor;
                b.ForeColor = InkColor;
                b.FlatAppearance.BorderColor = BorderColor;
                b.Click += (s, e) => send(q);
                chips.Controls.Add(b);
            }

            sendBtn.Click += (s, e) => send(input.Text);
            clearBtn.Click += (s, e) => { _chatHistory.Clear(); renderHistory(); };
            input.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; send(input.Text); } };

            bottom.Controls.AddRange(new Control[] { chips, input, sendBtn, clearBtn, settingsBtn });
            _contentHost.Controls.Add(chatLog);
            _contentHost.Controls.Add(bottom);
            renderHistory();
        }

        // ==================== 9. SUPPORT & TEAM ====================
        private void BuildSupportPage()
        {
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 0, 0, 18)
            };

            // Consultation form card
            var form = MakeCard(20);
            form.Width = 840;
            form.Height = 326;
            form.Controls.Add(new Label {  Text = T("Request Expert Consultation", "विशेषज्ञ परामर्श अनुरोध भेजें"), Font = F(12.2f, FontStyle.Bold), ForeColor = InkColor, Location = new Point(20, 14), AutoSize = true });

            var tName = new TextBox { Location = new Point(20, 68), Width = 250, Font = F(9.8f) };
            var tPhone = new TextBox { Location = new Point(290, 68), Width = 250, Font = F(9.8f) };
            var tEmail = new TextBox { Location = new Point(560, 68), Width = 250, Font = F(9.8f) };
            var tAddr = new TextBox { Location = new Point(20, 122), Width = 520, Font = F(9.8f) };
            var tCrop = new TextBox { Location = new Point(560, 122), Width = 250, Font = F(9.8f), Text = "Wheat" };
            var tIssue = new TextBox { Location = new Point(20, 178), Width = 790, Height = 64, Multiline = true, Font = F(9.8f) };

            var lblFile = MakeLabel(string.IsNullOrEmpty(_selectedAttachmentPath) ? T("No file attached (optional, max 5 MB)", "कोई फ़ाइल नहीं चुनी (अधिकतम 5 MB)") : Path.GetFileName(_selectedAttachmentPath), 178, 266, false);
            var pickBtn = MakeActionButton(T("Attach Photo", "फ़ोटो जोड़ें"), CardAltColor, InkColor, 148, 34);
            pickBtn.Location = new Point(20, 258);
            pickBtn.Click += (s, e) =>
            {
                using (var ofd = new OpenFileDialog { Filter = "Images & Videos|*.jpg;*.jpeg;*.png;*.mp4|All Files|*.*" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        var info = new FileInfo(ofd.FileName);
                        if (info.Length > 5 * 1024 * 1024)
                        {
                            MessageBox.Show(T("File must be smaller than 5 MB.", "फ़ाइल 5 MB से छोटी होनी चाहिए।"), "Kisaan Sathi");
                            return;
                        }
                        _selectedAttachmentPath = ofd.FileName;
                        lblFile.Text = info.Name + " (" + Math.Max(1, info.Length / 1024) + " KB)";
                    }
                }
            };

            var status = new Label { UseMnemonic = false,  Location = new Point(445, 266), AutoSize = true, Font = F(9f, FontStyle.Bold), ForeColor = AccentColor };
            var submitBtn = MakeActionButton(T("Send Request", "अनुरोध भेजें"), AccentColor, Color.White, 160, 36);
            submitBtn.Location = new Point(650, 256);
            submitBtn.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tName.Text) || string.IsNullOrWhiteSpace(tPhone.Text) || string.IsNullOrWhiteSpace(tIssue.Text))
                {
                    MessageBox.Show(T("Please enter your name, phone number, and farming issue.", "कृपया नाम, फोन नंबर और समस्या लिखें।"), "Kisaan Sathi");
                    return;
                }
                submitBtn.Enabled = false;
                status.ForeColor = MutedColor;
                status.Text = T("Sending…", "भेजा जा रहा है…");
                string n = tName.Text.Trim(), ph = tPhone.Text.Trim(), em = tEmail.Text.Trim(), ad = tAddr.Text.Trim(), cr = tCrop.Text.Trim(), iss = tIssue.Text.Trim(), att = _selectedAttachmentPath;
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    try
                    {
                        string ticket = SupportClient.Submit(n, ph, em, ad, cr, iss, att);
                        BeginInvoke((Action)(() =>
                        {
                            submitBtn.Enabled = true;
                            status.ForeColor = AccentColor;
                            status.Text = T("Sent! Ticket: ", "भेजा गया! टिकट: ") + ticket;
                            tIssue.Clear();
                            _selectedAttachmentPath = "";
                            lblFile.Text = T("No file attached (optional, max 5 MB)", "कोई फ़ाइल नहीं चुनी");
                        }));
                    }
                    catch (Exception ex)
                    {
                        BeginInvoke((Action)(() =>
                        {
                            submitBtn.Enabled = true;
                            status.ForeColor = Color.FromArgb(182, 54, 42);
                            status.Text = T("Failed: ", "विफल: ") + ex.Message;
                        }));
                    }
                });
            };

            form.Controls.AddRange(new Control[] {
                MakeLabel(T("Your Name *", "आपका नाम *"), 20, 46, true), tName,
                MakeLabel(T("Phone *", "फोन नंबर *"), 290, 46, true), tPhone,
                MakeLabel(T("Email", "ईमेल"), 560, 46, true), tEmail,
                MakeLabel(T("Village / District", "गांव / जिला"), 20, 100, true), tAddr,
                MakeLabel(T("Crop", "फसल"), 560, 100, true), tCrop,
                MakeLabel(T("Describe Your Farming Issue *", "अपनी कृषि समस्या लिखें *"), 20, 156, true), tIssue,
                pickBtn, lblFile, status, submitBtn
            });
            flow.Controls.Add(form);

            // Team header
            flow.Controls.Add(new Label { 
                Text = T("Group 11 IDT Project Team", "ग्रुप 11 आईडीटी प्रोजेक्ट टीम"),
                Font = F(12.2f, FontStyle.Bold),
                ForeColor = InkColor,
                AutoSize = true,
                Margin = new Padding(2, 10, 0, 10)
            });

            var tGrid = new FlowLayoutPanel { Width = 890, AutoSize = true };
            foreach (var m in KisaanData.Team)
            {
                var tc = MakeCard(14);
                tc.Width = 282;
                tc.Height = 124;
                var pic = new PictureBox
                {
                    Size = new Size(72, 72),
                    Location = new Point(14, 24),
                    BackColor = Color.Transparent,
                    SizeMode = PictureBoxSizeMode.Normal,
                    Image = MakeCircleAvatar(LoadEmbeddedImage(m.ResourceName), 72, m.FocusY, GoldColor)
                };
                tc.Controls.Add(pic);
                tc.Controls.Add(new Label { Text = m.Name, UseMnemonic = false, BackColor = Color.Transparent, Font = F(9.9f, FontStyle.Bold), ForeColor = InkColor, Location = new Point(96, 18), Size = new Size(176, 24) });
                tc.Controls.Add(new Label { Text = T(m.RoleEn, m.RoleHi), UseMnemonic = false, BackColor = Color.Transparent, Font = F(8.2f), ForeColor = MutedColor, Location = new Point(96, 44), Size = new Size(176, 36) });
                var phLbl = new LinkLabel { Text = m.Phone, BackColor = Color.Transparent, Font = F(8.8f, FontStyle.Bold), LinkColor = AccentColor, Location = new Point(96, 86), AutoSize = true };
                string phone = m.Phone;
                phLbl.LinkClicked += (s, e) => { Clipboard.SetText(phone); MessageBox.Show("Copied " + phone, "Kisaan Sathi"); };
                tc.Controls.Add(phLbl);
                tGrid.Controls.Add(tc);
            }
            flow.Controls.Add(tGrid);
            _contentHost.Controls.Add(flow);
        }

        // Helpers
        private Label MakeLabel(string text, int x, int y, bool bold)
        {
            return new Label
            {
                Text = text,
                UseMnemonic = false,
                Location = new Point(x, y),
                AutoSize = true,
                Font = F(8.9f, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = bold ? InkColor : MutedColor
            };
        }

        private void ShowAiSettingsDialog()
        {
            using (var dlg = new Form())
            {
                dlg.Text = T("AI Assistant Settings (Stored Locally)", "AI सहायक सेटिंग्स (केवल इस PC में सुरक्षित)");
                dlg.Size = new Size(490, 290);
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = BgColor;

                var info = new Label
                {
                    Text = T("Your API key is encrypted with Windows DPAPI and stored ONLY on this PC — never embedded inside Kisaan-Sathi.exe.", "आपकी API कुंजी Windows DPAPI से सुरक्षित रूप से केवल इस PC में सेव होती है — EXE में कभी शामिल नहीं होती।"),
                    UseMnemonic = false,
                    ForeColor = MutedColor,
                    Font = F(8.6f),
                    Location = new Point(20, 14),
                    Size = new Size(435, 38)
                };
                var lblKey = MakeLabel(T("Gemini API Key (AIza…)", "Gemini API कुंजी (AIza…)"), 20, 62, true);
                var txtKey = new TextBox
                {
                    Location = new Point(20, 84),
                    Width = 435,
                    UseSystemPasswordChar = true,
                    Font = F(9.8f),
                    Text = LocalStore.UnprotectSecret(_settings.EncryptedApiKey)
                };
                var lblModel = MakeLabel(T("Model", "मॉडल"), 20, 122, true);
                var txtModel = new TextBox
                {
                    Location = new Point(20, 144),
                    Width = 260,
                    Font = F(9.8f),
                    Text = string.IsNullOrWhiteSpace(_settings.AiModel) ? "gemini-2.5-flash" : _settings.AiModel
                };
                var status = new Label { Location = new Point(20, 180), Size = new Size(435, 22), Font = F(8.6f, FontStyle.Bold), ForeColor = AccentColor };

                var saveBtn = MakeActionButton(T("Save Key", "सेव करें"), AccentColor, Color.White, 120, 34);
                saveBtn.Location = new Point(335, 206);
                saveBtn.Click += (s, e) =>
                {
                    _settings.EncryptedApiKey = LocalStore.ProtectSecret(txtKey.Text);
                    _settings.AiModel = string.IsNullOrWhiteSpace(txtModel.Text) ? "gemini-2.5-flash" : txtModel.Text.Trim();
                    LocalStore.SaveSettings(_settings);
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                };
                var clearKeyBtn = MakeActionButton(T("Remove Key", "हटाएं"), Color.FromArgb(168, 56, 46), Color.White, 110, 34);
                clearKeyBtn.Location = new Point(214, 206);
                clearKeyBtn.Click += (s, e) =>
                {
                    txtKey.Clear();
                    _settings.EncryptedApiKey = "";
                    LocalStore.SaveSettings(_settings);
                    status.Text = T("Key removed.", "कुंजी हटा दी गई।");
                };
                dlg.Controls.AddRange(new Control[] { info, lblKey, txtKey, lblModel, txtModel, status, clearKeyBtn, saveBtn });
                dlg.ShowDialog(this);
            }
        }

        private static Image MakeCircleAvatar(Image src, int size, float focusY, Color ringColor)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);

                int pad = 3;
                var inner = new Rectangle(pad, pad, size - pad * 2, size - pad * 2);
                using (var clip = new GraphicsPath())
                {
                    clip.AddEllipse(inner);
                    g.SetClip(clip);
                    if (src != null)
                    {
                        float scale = Math.Max((float)inner.Width / src.Width, (float)inner.Height / src.Height);
                        int drawW = (int)Math.Ceiling(src.Width * scale);
                        int drawH = (int)Math.Ceiling(src.Height * scale);
                        int drawX = inner.X + (inner.Width - drawW) / 2;
                        int idealTop = inner.Y + (inner.Height / 2) - (int)(drawH * focusY);
                        int minTop = inner.Bottom - drawH;
                        int maxTop = inner.Y;
                        int drawY = Math.Max(minTop, Math.Min(maxTop, idealTop));
                        g.DrawImage(src, drawX, drawY, drawW, drawH);
                    }
                    g.ResetClip();
                }
                using (var pen = new Pen(ringColor, 3f))
                {
                    g.DrawEllipse(pen, 2, 2, size - 4, size - 4);
                }
            }
            return bmp;
        }

        private void AppendHeading(RichTextBox box, string text)
        {
            box.SelectionFont = F(14f, FontStyle.Bold);
            box.SelectionColor = InkColor;
            box.AppendText(text + "\n\n");
        }

        private void AppendField(RichTextBox box, string label, string value)
        {
            box.SelectionFont = F(9.8f, FontStyle.Bold);
            box.SelectionColor = AccentColor;
            box.AppendText(label + ": ");
            box.SelectionFont = F(9.8f);
            box.SelectionColor = TextColor;
            box.AppendText(value + "\n\n");
        }

        private void AppendBullets(RichTextBox box, string heading, string[] items)
        {
            box.SelectionFont = F(10.5f, FontStyle.Bold);
            box.SelectionColor = InkColor;
            box.AppendText(heading + "\n");
            box.SelectionFont = F(9.6f);
            box.SelectionColor = TextColor;
            foreach (var it in items) box.AppendText("  •  " + it + "\n");
            box.AppendText("\n");
        }

        private static void OpenUrl(string url)
        {
            try { Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show("Could not open link: " + ex.Message, "Kisaan Sathi"); }
        }
    }
}
