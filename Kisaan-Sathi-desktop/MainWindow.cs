using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Media.Transformation;
using Avalonia.Styling;
using Avalonia.Threading;

namespace KisaanSathiDesktop
{
    public class MainWindow : Window
    {
        private readonly AppSettings _settings;
        private readonly List<CropReminder> _reminders;
        private readonly List<FarmExpense> _expenses;
        private readonly List<FarmDiaryEntry> _diary;
        private readonly ScrollViewer _contentHost = new();
        private readonly StackPanel _navBar = new() { Orientation = Orientation.Vertical, Spacing = 7 };
        private readonly Border _topBar = new();
        private readonly Border _sideBar = new();
        private readonly StackPanel _sideFooter = new() { Spacing = 4 };
        private readonly StackPanel _topBrand = new() { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        private readonly TextBlock _topStatusTxt = new() { FontSize = 11.5, Foreground = new SolidColorBrush(Color.Parse("#D7F0E0")), VerticalAlignment = VerticalAlignment.Center };
        private readonly Dictionary<string, Bitmap> _bitmapCache = new();
        private readonly DispatcherTimer _animTimer;
        private double _phase;

        // Animated references updated on Home when visible
        private Border _heroOrb1;
        private Border _heroOrb2;
        private Border _heroPulseRing;
        private Border _weatherPulseRing;

        private string _activeTab = "home";
        private string _pestSearch = "";
        private WeatherData _weather;
        private string _weatherError = "";

        private bool Dark => _settings.IsDarkMode;
        private bool Hi => _settings.IsHindi;
        private double Fs(double size) => size * (_settings.FontScale <= 0 ? 1.0 : _settings.FontScale);

        private IBrush BgBrush => new SolidColorBrush(Color.Parse(Dark ? "#0D1511" : "#EEF4EE"));
        private IBrush CardBrush => new SolidColorBrush(Color.Parse(Dark ? "#17241C" : "#FFFFFF"));
        private IBrush SurfaceVarBrush => new SolidColorBrush(Color.Parse(Dark ? "#1E3025" : "#E6F3E8"));
        private IBrush InkBrush => new SolidColorBrush(Color.Parse(Dark ? "#EBF7F0" : "#122E22"));
        private IBrush MutedBrush => new SolidColorBrush(Color.Parse(Dark ? "#9FBCAA" : "#4E6658"));
        private IBrush GreenDeep => new SolidColorBrush(Color.Parse("#124D39"));
        private IBrush GreenAccent => new SolidColorBrush(Color.Parse(Dark ? "#66D190" : "#1B6B4D"));
        private IBrush GoldBrush => new SolidColorBrush(Color.Parse("#D9A441"));
        private IBrush GoldSoft => new SolidColorBrush(Color.Parse("#FAE39F"));
        private IBrush BorderCol => new SolidColorBrush(Color.Parse(Dark ? "#2A4032" : "#CFE0D1"));
        private IBrush HoverBorderCol => new SolidColorBrush(Color.Parse(Dark ? "#4EA875" : "#70B58A"));
        private BoxShadows CardShadow => new(new BoxShadow
        {
            OffsetX = 0, OffsetY = 8, Blur = 22, Spread = -2,
            Color = Color.Parse(Dark ? "#45000000" : "#1A0C3527")
        });
        private BoxShadows CardHoverShadow => new(new BoxShadow
        {
            OffsetX = 0, OffsetY = 14, Blur = 30, Spread = -2,
            Color = Color.Parse(Dark ? "#66000000" : "#280C3527")
        });
        private BoxShadows HeroShadow => new(new BoxShadow
        {
            OffsetX = 0, OffsetY = 16, Blur = 38, Spread = -4,
            Color = Color.Parse(Dark ? "#70000000" : "#380B3B2A")
        });
        private LinearGradientBrush HeroGradient => new()
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new GradientStop(Color.Parse("#092B1F"), 0),
                new GradientStop(Color.Parse("#14543D"), 0.56),
                new GradientStop(Color.Parse("#267A4E"), 1)
            }
        };
        private LinearGradientBrush ActiveNavGradient => new()
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new GradientStop(Color.Parse("#114B37"), 0),
                new GradientStop(Color.Parse("#1F6F4E"), 1)
            }
        };

        public MainWindow()
        {
            _settings = CrossStore.LoadSettings();
            _reminders = CrossStore.LoadReminders();
            _expenses = CrossStore.LoadExpenses();
            _diary = CrossStore.LoadDiary();

            Title = "Kisaan Sathi";
            Width = 1120;
            Height = 740;
            MinWidth = 780;
            MinHeight = 560;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            var iconBmp = LoadEmbeddedBitmap("kisaan-sathi-icon.jpeg");
            if (iconBmp != null) Icon = new WindowIcon(iconBmp);

            var root = new DockPanel();
            var topDock = new DockPanel();
            _topStatusTxt.Margin = new Thickness(0, 0, 4, 0);
            DockPanel.SetDock(_topStatusTxt, Dock.Right);
            topDock.Children.Add(_topStatusTxt);
            topDock.Children.Add(_topBrand);
            _topBar.Padding = new Thickness(20, 12);
            _topBar.Background = HeroGradient;
            _topBar.Child = topDock;
            DockPanel.SetDock(_topBar, Dock.Top);

            // Sleek left sidebar
            var sideInner = new DockPanel { LastChildFill = true };
            _sideFooter.Margin = new Thickness(2, 10, 2, 2);
            DockPanel.SetDock(_sideFooter, Dock.Bottom);
            sideInner.Children.Add(_sideFooter);
            var sideTitle = new TextBlock
            {
                Text = "WORKSPACE",
                FontSize = 10,
                FontWeight = FontWeight.Bold,
                LetterSpacing = 1.1,
                Foreground = new SolidColorBrush(Color.Parse("#7E9B89")),
                Margin = new Thickness(12, 4, 0, 10)
            };
            DockPanel.SetDock(sideTitle, Dock.Top);
            sideInner.Children.Add(sideTitle);
            sideInner.Children.Add(_navBar);
            _sideBar.Width = 232;
            _sideBar.Padding = new Thickness(14, 16);
            _sideBar.Child = sideInner;
            DockPanel.SetDock(_sideBar, Dock.Left);

            root.Children.Add(_topBar);
            root.Children.Add(_sideBar);
            root.Children.Add(_contentHost);
            Content = root;

            KeyDown += OnShortcutKeyDown;

            // Smooth ~30 FPS ambient motion timer for breathing hero orbs & pulsing live dots
            _animTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
            _animTimer.Tick += (_, _) => TickAmbientMotion();
            _animTimer.Start();
            Closed += (_, _) => _animTimer.Stop();

            ApplyTheme();
            RenderTab("home");
            _ = RefreshWeatherAsync(_settings.LastCity);
        }

        private void TickAmbientMotion()
        {
            _phase += 0.045;
            if (_heroOrb1 != null)
            {
                double x = Math.Sin(_phase * 0.8) * 18;
                double y = Math.Cos(_phase * 0.65) * 14;
                double s = 1.0 + Math.Sin(_phase * 0.7) * 0.07;
                _heroOrb1.RenderTransform = TransformOperations.Parse($"translate({x:0.0}px, {y:0.0}px) scale({s:0.000})");
                _heroOrb1.Opacity = 0.22 + (Math.Sin(_phase * 0.7) * 0.06);
            }
            if (_heroOrb2 != null)
            {
                double x = Math.Cos(_phase * 0.7) * 16;
                double y = Math.Sin(_phase * 0.6) * 12;
                double s = 1.0 + Math.Cos(_phase * 0.8) * 0.08;
                _heroOrb2.RenderTransform = TransformOperations.Parse($"translate({x:0.0}px, {y:0.0}px) scale({s:0.000})");
                _heroOrb2.Opacity = 0.16 + (Math.Cos(_phase * 0.75) * 0.05);
            }
            double pulseT = (_phase * 0.55) % 1.0; // 0..1 repeating pulse ring
            double pScale = 1.0 + pulseT * 1.45;
            double pAlpha = Math.Max(0, (1.0 - pulseT) * 0.65);
            if (_heroPulseRing != null)
            {
                _heroPulseRing.RenderTransform = TransformOperations.Parse($"scale({pScale:0.000})");
                _heroPulseRing.Opacity = pAlpha;
            }
            if (_weatherPulseRing != null)
            {
                _weatherPulseRing.RenderTransform = TransformOperations.Parse($"scale({pScale:0.000})");
                _weatherPulseRing.Opacity = pAlpha;
            }
        }

        private void OnShortcutKeyDown(object sender, KeyEventArgs e)
        {
            if (!e.KeyModifiers.HasFlag(KeyModifiers.Control)) return;
            switch (e.Key)
            {
                case Key.D1: RenderTab("home"); break;
                case Key.D2: RenderTab("guides"); break;
                case Key.D3: RenderTab("tools"); break;
                case Key.D4: RenderTab("contact"); break;
                case Key.D5: RenderTab("settings"); break;
                case Key.D:
                    _settings.IsDarkMode = !_settings.IsDarkMode;
                    CrossStore.SaveSettings(_settings);
                    ApplyTheme();
                    RenderTab(_activeTab);
                    break;
                case Key.L:
                    _settings.IsHindi = !_settings.IsHindi;
                    CrossStore.SaveSettings(_settings);
                    ApplyTheme();
                    RenderTab(_activeTab);
                    break;
            }
        }

        private Bitmap LoadEmbeddedBitmap(string fileName)
        {
            if (_bitmapCache.TryGetValue(fileName, out var cached)) return cached;
            var asm = Assembly.GetExecutingAssembly();
            string resName = asm.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));
            if (resName == null) return null;
            using Stream s = asm.GetManifestResourceStream(resName);
            if (s == null) return null;
            var bmp = new Bitmap(s);
            _bitmapCache[fileName] = bmp;
            return bmp;
        }

        private Control MakeCircleAvatar(string fileName, double size, float focusY = 0.25f)
        {
            var bmp = LoadEmbeddedBitmap(fileName);
            var ring = new Border
            {
                Width = size + 6,
                Height = size + 6,
                CornerRadius = new CornerRadius((size + 6) / 2),
                BorderBrush = GoldBrush,
                BorderThickness = new Thickness(2.5),
                Background = SurfaceVarBrush,
                BoxShadow = new BoxShadows(new BoxShadow { OffsetX = 0, OffsetY = 4, Blur = 12, Color = Color.Parse("#28000000") }),
                ClipToBounds = true
            };
            if (bmp != null)
            {
                int srcW = bmp.PixelSize.Width;
                int srcH = bmp.PixelSize.Height;
                int side = Math.Min(srcW, srcH);
                int x = (srcW - side) / 2;
                int y = (int)Math.Clamp(srcH * focusY - side / 2.0, 0, Math.Max(0, srcH - side));
                var cropped = new CroppedBitmap(bmp, new PixelRect(x, y, side, side));
                ring.Child = new Border
                {
                    Width = size,
                    Height = size,
                    CornerRadius = new CornerRadius(size / 2),
                    ClipToBounds = true,
                    Child = new Image { Source = cropped, Stretch = Stretch.UniformToFill }
                };
            }
            return ring;
        }

        private Control MakePulseDot(Color color, bool isHero)
        {
            var host = new Grid { Width = 14, Height = 14, VerticalAlignment = VerticalAlignment.Center };
            var ring = new Border
            {
                Width = 8, Height = 8, CornerRadius = new CornerRadius(4),
                Background = new SolidColorBrush(color),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                RenderTransformOrigin = RelativePoint.Center
            };
            var core = new Border
            {
                Width = 7, Height = 7, CornerRadius = new CornerRadius(3.5),
                Background = new SolidColorBrush(color),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            if (isHero) _heroPulseRing = ring; else _weatherPulseRing = ring;
            host.Children.Add(ring);
            host.Children.Add(core);
            return host;
        }

        private Control MakeIconBadge(string glyph, string bgHex, string fgHex, double size = 44) => new Border
        {
            Width = size, Height = size, CornerRadius = new CornerRadius(13),
            Background = new SolidColorBrush(Color.Parse(bgHex)),
            Child = new TextBlock
            {
                Text = glyph, FontSize = size * 0.44,
                Foreground = new SolidColorBrush(Color.Parse(fgHex)),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };

        private void ApplyTheme()
        {
            Application.Current.RequestedThemeVariant = Dark ? ThemeVariant.Dark : ThemeVariant.Light;
            Background = BgBrush;
            _sideBar.Background = CardBrush;
            _sideBar.BorderBrush = BorderCol;
            _sideBar.BorderThickness = new Thickness(0, 0, 1, 0);
            _topStatusTxt.Text = _weather != null
                ? $"{FormatTemp(_weather.TempC)} · {_weather.Condition}  |  {(_settings.IsHindi ? "हिंदी" : "EN")}"
                : (_settings.IsHindi ? "ऑफ़लाइन गाइड तैयार  |  हिंदी" : "Offline Guides Ready  |  EN");

            _sideFooter.Children.Clear();
            _sideFooter.Children.Add(new Border
            {
                Background = SurfaceVarBrush,
                BorderBrush = BorderCol,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(12, 10),
                Child = new StackPanel
                {
                    Spacing = 2,
                    Children =
                    {
                        new TextBlock { Text = Hi ? "एक समान डेस्कटॉप ऐप" : "Unified Desktop App", FontSize = 11.5, FontWeight = FontWeight.Bold, Foreground = GreenAccent },
                        new TextBlock { Text = "Windows & Linux · v2.1", FontSize = 10, Foreground = MutedBrush },
                        new TextBlock { Text = "Ctrl+D Theme · Ctrl+L Lang", FontSize = 9.5, Foreground = MutedBrush }
                    }
                }
            });

            _topBrand.Children.Clear();
            var iconBmp = LoadEmbeddedBitmap("kisaan-sathi-icon.jpeg");
            if (iconBmp != null)
            {
                _topBrand.Children.Add(new Border
                {
                    Width = 36, Height = 36, CornerRadius = new CornerRadius(10), ClipToBounds = true,
                    BorderBrush = new SolidColorBrush(Color.FromArgb(110, 255, 255, 255)),
                    BorderThickness = new Thickness(1.2),
                    Child = new Image { Source = iconBmp, Stretch = Stretch.UniformToFill }
                });
            }
            _topBrand.Children.Add(new TextBlock
            {
                Text = Hi ? "किसान साथी" : "Kisaan Sathi",
                FontWeight = FontWeight.ExtraBold, FontSize = 18.5, Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center
            });
            _topBrand.Children.Add(new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(55, 245, 206, 103)),
                BorderBrush = GoldSoft, BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(999), Padding = new Thickness(9, 2),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock { Text = Hi ? "डेस्कटॉप v2.1" : "Desktop v2.1", FontSize = 10, FontWeight = FontWeight.Bold, Foreground = GoldSoft }
            });
            BuildNavBar();
        }

        private void BuildNavBar()
        {
            _navBar.Children.Clear();
            var tabs = new[]
            {
                ("home", "⌂", Hi ? "होम" : "Home", "Ctrl+1"),
                ("guides", "☰", Hi ? "गाइड" : "Guides", "Ctrl+2"),
                ("tools", "⚙", Hi ? "टूल" : "Tools", "Ctrl+3"),
                ("contact", "☎", Hi ? "संपर्क व टीम" : "Contact & Team", "Ctrl+4"),
                ("settings", "◐", Hi ? "सेटिंग्स" : "Settings", "Ctrl+5")
            };
            foreach (var (key, glyph, label, hint) in tabs)
            {
                bool active = _activeTab == key
                    || (_activeTab.StartsWith("guide_") && key == "guides")
                    || (_activeTab.StartsWith("tool_") && key == "tools");
                var inner = new DockPanel();
                if (active)
                {
                    var accentBar = new Border
                    {
                        Width = 3.5, Height = 20, CornerRadius = new CornerRadius(2),
                        Background = GoldSoft, Margin = new Thickness(0, 0, 9, 0),
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    DockPanel.SetDock(accentBar, Dock.Left);
                    inner.Children.Add(accentBar);
                }
                var kbd = new TextBlock
                {
                    Text = hint,
                    FontSize = 9.5,
                    Foreground = active ? new SolidColorBrush(Color.FromArgb(215, 250, 227, 159)) : MutedBrush,
                    VerticalAlignment = VerticalAlignment.Center
                };
                DockPanel.SetDock(kbd, Dock.Right);
                inner.Children.Add(kbd);

                var leftRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 9, VerticalAlignment = VerticalAlignment.Center };
                leftRow.Children.Add(new TextBlock
                {
                    Text = glyph, FontSize = 14, Width = 18, TextAlignment = TextAlignment.Center,
                    Foreground = active ? GoldSoft : GreenAccent,
                    VerticalAlignment = VerticalAlignment.Center
                });
                leftRow.Children.Add(new TextBlock
                {
                    Text = label,
                    FontSize = Fs(13),
                    FontWeight = active ? FontWeight.Bold : FontWeight.Medium,
                    Foreground = active ? Brushes.White : InkBrush,
                    VerticalAlignment = VerticalAlignment.Center
                });
                inner.Children.Add(leftRow);

                var btn = new Button
                {
                    Content = inner,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    HorizontalContentAlignment = HorizontalAlignment.Stretch,
                    Padding = new Thickness(12, 11),
                    CornerRadius = new CornerRadius(13),
                    Background = active ? ActiveNavGradient : Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Transitions = new Transitions
                    {
                        new TransformOperationsTransition { Property = RenderTransformProperty, Duration = TimeSpan.FromMilliseconds(160), Easing = new CubicEaseOut() }
                    }
                };
                if (!active)
                {
                    btn.PointerEntered += (_, _) =>
                    {
                        btn.Background = SurfaceVarBrush;
                        btn.RenderTransform = TransformOperations.Parse("translateX(4px)");
                    };
                    btn.PointerExited += (_, _) =>
                    {
                        btn.Background = Brushes.Transparent;
                        btn.RenderTransform = TransformOperations.Parse("translateX(0px)");
                    };
                }
                string k = key;
                btn.Click += (_, _) => RenderTab(k);
                _navBar.Children.Add(btn);
            }
        }

        private Border MakeCard(Control child, double pad = 18, IBrush bg = null, double radius = 18, bool liftOnHover = false)
        {
            var card = new Border
            {
                Background = bg ?? CardBrush,
                BorderBrush = BorderCol,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(radius),
                Padding = new Thickness(pad),
                BoxShadow = CardShadow,
                Child = child,
                Transitions = new Transitions
                {
                    new TransformOperationsTransition { Property = RenderTransformProperty, Duration = TimeSpan.FromMilliseconds(190), Easing = new CubicEaseOut() },
                    new BrushTransition { Property = BorderBrushProperty, Duration = TimeSpan.FromMilliseconds(190) }
                }
            };
            if (liftOnHover)
            {
                card.PointerEntered += (_, _) =>
                {
                    card.RenderTransform = TransformOperations.Parse("translateY(-3px)");
                    card.BorderBrush = HoverBorderCol;
                    card.BoxShadow = CardHoverShadow;
                };
                card.PointerExited += (_, _) =>
                {
                    card.RenderTransform = TransformOperations.Parse("translateY(0px)");
                    card.BorderBrush = BorderCol;
                    card.BoxShadow = CardShadow;
                };
            }
            return card;
        }

        private Control MakeSectionHeading(string title, string subtitle = null)
        {
            var sp = new StackPanel { Spacing = 4, Margin = new Thickness(0, 2, 0, 2) };
            sp.Children.Add(new TextBlock { Text = title, FontSize = Fs(23), FontWeight = FontWeight.ExtraBold, Foreground = InkBrush });
            sp.Children.Add(new Border { Width = 54, Height = 3.5, CornerRadius = new CornerRadius(2), Background = GoldBrush, HorizontalAlignment = HorizontalAlignment.Left });
            if (!string.IsNullOrEmpty(subtitle))
                sp.Children.Add(new TextBlock { Text = subtitle, FontSize = Fs(12.8), Foreground = MutedBrush, Margin = new Thickness(0, 2, 0, 0) });
            return sp;
        }

        private string FormatTemp(double c) => _settings.UseFahrenheit ? $"{c * 9 / 5 + 32:0.#}°F" : $"{c:0.#}°C";

        private void RenderTab(string tab)
        {
            _activeTab = tab;
            _heroOrb1 = null;
            _heroOrb2 = null;
            _heroPulseRing = null;
            _weatherPulseRing = null;
            BuildNavBar();

            var stack = new StackPanel
            {
                Spacing = 16,
                Margin = new Thickness(28, 22, 28, 28),
                MaxWidth = 980,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Opacity = 0,
                RenderTransform = TransformOperations.Parse("translateY(16px)"),
                Transitions = new Transitions
                {
                    new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(260), Easing = new CubicEaseOut() },
                    new TransformOperationsTransition { Property = RenderTransformProperty, Duration = TimeSpan.FromMilliseconds(290), Easing = new CubicEaseOut() }
                }
            };
            switch (tab)
            {
                case "home": BuildHome(stack); break;
                case "guides": BuildGuidesHub(stack); break;
                case "guide_crops": BuildCropsPage(stack); break;
                case "guide_irrigation": BuildIrrigationGuide(stack); break;
                case "guide_pests": BuildPestsPage(stack); break;
                case "guide_schemes": BuildSchemesPage(stack); break;
                case "tools": BuildToolsHub(stack); break;
                case "tool_irrigation": BuildIrrigationTool(stack); break;
                case "tool_reminders": BuildRemindersTool(stack); break;
                case "tool_msp": BuildMspTool(stack); break;
                case "tool_profit": BuildProfitTool(stack); break;
                case "tool_soil": BuildSoilTool(stack); break;
                case "tool_seed": BuildSeedTool(stack); break;
                case "tool_diary": BuildDiaryTool(stack); break;
                case "tool_scheme_finder": BuildSchemeFinderTool(stack); break;
                case "contact": BuildContactPage(stack); break;
                case "settings": BuildSettingsPage(stack); break;
            }
            _contentHost.Content = stack;
            _contentHost.Offset = new Vector(0, 0);

            // Trigger smooth page glide-in after attaching to the visual tree
            Dispatcher.UIThread.Post(() =>
            {
                stack.Opacity = 1;
                stack.RenderTransform = TransformOperations.Parse("translateY(0px)");
            }, DispatcherPriority.Loaded);
        }

        private void BuildHome(StackPanel stack)
        {
            // Alive Hero Banner with drifting ambient glow orbs + pulsing live pill
            var heroShell = new Border
            {
                CornerRadius = new CornerRadius(22),
                Background = HeroGradient,
                BoxShadow = HeroShadow,
                ClipToBounds = true
            };
            var heroLayer = new Grid();

            _heroOrb1 = new Border
            {
                Width = 220, Height = 220, CornerRadius = new CornerRadius(110),
                HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, -70, -50, 0),
                Opacity = 0.24,
                RenderTransformOrigin = RelativePoint.Center,
                Background = new RadialGradientBrush
                {
                    GradientStops = new GradientStops
                    {
                        new GradientStop(Color.Parse("#F5CE67"), 0),
                        new GradientStop(Color.Parse("#00F5CE67"), 1)
                    }
                }
            };
            _heroOrb2 = new Border
            {
                Width = 190, Height = 190, CornerRadius = new CornerRadius(95),
                HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(-45, 0, 0, -65),
                Opacity = 0.18,
                RenderTransformOrigin = RelativePoint.Center,
                Background = new RadialGradientBrush
                {
                    GradientStops = new GradientStops
                    {
                        new GradientStop(Color.Parse("#6EE7A2"), 0),
                        new GradientStop(Color.Parse("#006EE7A2"), 1)
                    }
                }
            };
            heroLayer.Children.Add(_heroOrb1);
            heroLayer.Children.Add(_heroOrb2);

            var heroGrid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Margin = new Thickness(28, 26) };
            var iconBmp = LoadEmbeddedBitmap("kisaan-sathi-icon.jpeg");
            if (iconBmp != null)
            {
                var iconFrame = new Border
                {
                    Width = 92, Height = 92, CornerRadius = new CornerRadius(24),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(165, 250, 227, 159)),
                    BorderThickness = new Thickness(2.2), ClipToBounds = true, Margin = new Thickness(0, 0, 22, 0),
                    BoxShadow = new BoxShadows(new BoxShadow { OffsetX = 0, OffsetY = 8, Blur = 20, Color = Color.Parse("#45000000") }),
                    VerticalAlignment = VerticalAlignment.Center,
                    Child = new Image { Source = iconBmp, Stretch = Stretch.UniformToFill }
                };
                Grid.SetColumn(iconFrame, 0);
                heroGrid.Children.Add(iconFrame);
            }
            var heroText = new StackPanel { Spacing = 8 };
            var liveBadgeRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
            liveBadgeRow.Children.Add(MakePulseDot(Color.Parse("#FAE39F"), true));
            liveBadgeRow.Children.Add(new TextBlock
            {
                Text = Hi ? "लाइव मौसम और ऑफ़लाइन गाइड तैयार" : "Live Weather & Offline Guides Ready",
                FontSize = Fs(11), FontWeight = FontWeight.Bold, Foreground = GoldSoft
            });
            heroText.Children.Add(new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(42, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(80, 250, 227, 159)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(999),
                Padding = new Thickness(10, 4),
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = liveBadgeRow
            });
            heroText.Children.Add(new TextBlock { Text = Hi ? "किसान साथी" : "Kisaan Sathi", FontSize = Fs(33), FontWeight = FontWeight.ExtraBold, Foreground = Brushes.White });
            heroText.Children.Add(new TextBlock { Text = Hi ? "स्मार्ट खेती, खुशहाल किसान" : "Smart Farming, Happy Farmers", FontSize = Fs(14.5), Foreground = GoldSoft, FontWeight = FontWeight.SemiBold });
            heroText.Children.Add(new TextBlock { Text = Hi ? "फसल मार्गदर्शन, 7-दिन का लाइव मौसम, सिंचाई कैलकुलेटर, कीट नियंत्रण और सरकारी योजनाएं — Windows और Linux के लिए एक समान तेज़ नेटिव ऐप।" : "Crop guidance, live 7-day weather, irrigation planner, pest care, and schemes — built identically for Windows & Linux.", FontSize = Fs(13), Foreground = new SolidColorBrush(Color.Parse("#E3F5EA")), TextWrapping = TextWrapping.Wrap });

            var ctaRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Margin = new Thickness(0, 6, 0, 0) };
            var guidesBtn = new Button { Content = Hi ? "खेती मार्गदर्शन खोलें →" : "Explore Guides →", Background = GoldBrush, Foreground = new SolidColorBrush(Color.Parse("#173B2C")), FontWeight = FontWeight.ExtraBold, Padding = new Thickness(20, 10), CornerRadius = new CornerRadius(999) };
            guidesBtn.Click += (_, _) => RenderTab("guides");
            var toolsBtn = new Button { Content = Hi ? "सिंचाई कैलकुलेटर" : "Water Calculator", Background = new SolidColorBrush(Color.FromArgb(48, 255, 255, 255)), BorderBrush = new SolidColorBrush(Color.FromArgb(120, 255, 255, 255)), BorderThickness = new Thickness(1), Foreground = Brushes.White, FontWeight = FontWeight.Bold, Padding = new Thickness(18, 10), CornerRadius = new CornerRadius(999) };
            toolsBtn.Click += (_, _) => RenderTab("tools");
            ctaRow.Children.Add(guidesBtn);
            ctaRow.Children.Add(toolsBtn);
            heroText.Children.Add(ctaRow);

            Grid.SetColumn(heroText, 1);
            heroGrid.Children.Add(heroText);
            heroLayer.Children.Add(heroGrid);
            heroShell.Child = heroLayer;
            stack.Children.Add(heroShell);

            // 4 Interactive Hover-Lift KPI Tiles
            var kpiGrid = new UniformGrid { Columns = 4 };
            var kpis = new[]
            {
                ("5", Hi ? "प्रमुख फसलें" : "Crop Guides", "#1F6A4F"),
                ("5", Hi ? "सरकारी योजनाएं" : "Govt. Schemes", "#512DA8"),
                ("7-Day", Hi ? "लाइव मौसम" : "Live Forecast", "#1976D2"),
                ("Ctrl+1–5", Hi ? "कीबोर्ड शॉर्टकट" : "Quick Shortcuts", "#B7790F")
            };
            for (int i = 0; i < kpis.Length; i++)
            {
                var (big, sub, accent) = kpis[i];
                var sp = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, Spacing = 3 };
                sp.Children.Add(new Border { Width = 32, Height = 3, CornerRadius = new CornerRadius(2), Background = new SolidColorBrush(Color.Parse(accent)), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 4) });
                sp.Children.Add(new TextBlock { Text = big, FontSize = Fs(21), FontWeight = FontWeight.ExtraBold, Foreground = InkBrush, HorizontalAlignment = HorizontalAlignment.Center });
                sp.Children.Add(new TextBlock { Text = sub, FontSize = Fs(11.5), Foreground = MutedBrush, HorizontalAlignment = HorizontalAlignment.Center });
                var card = MakeCard(sp, 14, CardBrush, 16, liftOnHover: true);
                card.Margin = new Thickness(0, 0, i == 3 ? 0 : 10, 0);
                kpiGrid.Children.Add(card);
            }
            stack.Children.Add(kpiGrid);

            // Live 7-day weather card with pulsing dot, city picker & °C/°F toggle
            var wStack = new StackPanel { Spacing = 12 };
            var wTop = new DockPanel();
            var wControls = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            var cityBox = new ComboBox { ItemsSource = KisaanData.Districts, SelectedItem = KisaanData.Districts.Contains(_settings.LastCity) ? _settings.LastCity : KisaanData.Districts[0], Width = 200 };
            cityBox.SelectionChanged += async (_, _) =>
            {
                if (cityBox.SelectedItem is string c) { _settings.LastCity = c; CrossStore.SaveSettings(_settings); await RefreshWeatherAsync(c); }
            };
            var unitBtn = new Button { Content = _settings.UseFahrenheit ? "°F" : "°C", CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 6) };
            unitBtn.Click += (_, _) => { _settings.UseFahrenheit = !_settings.UseFahrenheit; CrossStore.SaveSettings(_settings); ApplyTheme(); RenderTab("home"); };
            var refBtn = new Button { Content = Hi ? "रीफ्रेश" : "Refresh", Background = GreenDeep, Foreground = Brushes.White, CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 6) };
            refBtn.Click += async (_, _) => await RefreshWeatherAsync(_settings.LastCity);
            wControls.Children.Add(cityBox);
            wControls.Children.Add(unitBtn);
            wControls.Children.Add(refBtn);
            DockPanel.SetDock(wControls, Dock.Right);
            wTop.Children.Add(wControls);

            var wTitleRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
            wTitleRow.Children.Add(MakePulseDot(Color.Parse("#2B8A57"), false));
            wTitleRow.Children.Add(new TextBlock { Text = Hi ? "लाइव मौसम और छिड़काव सलाह" : "Live Farm Weather & 7-Day Forecast", FontSize = Fs(16.5), FontWeight = FontWeight.Bold, Foreground = InkBrush, VerticalAlignment = VerticalAlignment.Center });
            wTop.Children.Add(wTitleRow);
            wStack.Children.Add(wTop);

            if (_weather == null)
            {
                wStack.Children.Add(new TextBlock { Text = string.IsNullOrEmpty(_weatherError) ? (Hi ? "मौसम लोड हो रहा है..." : "Loading live Open-Meteo weather...") : _weatherError, FontSize = Fs(13), Foreground = MutedBrush });
            }
            else
            {
                var sprayCol = _weather.SprayStatus == "SAFE" ? "#2E7D32" : (_weather.SprayStatus == "CAUTION" ? "#B7790F" : "#C62828");
                var curRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 18, VerticalAlignment = VerticalAlignment.Center };
                curRow.Children.Add(new TextBlock { Text = FormatTemp(_weather.TempC), FontSize = Fs(36), FontWeight = FontWeight.ExtraBold, Foreground = GreenAccent });
                var meta = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 2 };
                meta.Children.Add(new TextBlock { Text = $"{_weather.Condition}  •  {_weather.Location}", FontSize = Fs(14), FontWeight = FontWeight.Bold, Foreground = InkBrush });
                meta.Children.Add(new TextBlock { Text = $"Feels {FormatTemp(_weather.FeelsLikeC)}  •  Humidity {_weather.Humidity}%  •  Wind {_weather.WindKmh:0.#} km/h  •  Updated {_weather.UpdatedAt}", FontSize = Fs(12), Foreground = MutedBrush });
                curRow.Children.Add(meta);
                curRow.Children.Add(new Border
                {
                    Background = new SolidColorBrush(Color.Parse(sprayCol)), CornerRadius = new CornerRadius(999),
                    Padding = new Thickness(14, 5), VerticalAlignment = VerticalAlignment.Center,
                    BoxShadow = new BoxShadows(new BoxShadow { OffsetX = 0, OffsetY = 4, Blur = 10, Color = Color.Parse("#30000000") }),
                    Child = new TextBlock { Text = $"Spray: {_weather.SprayStatus}", FontSize = Fs(11.5), FontWeight = FontWeight.Bold, Foreground = Brushes.White }
                });
                wStack.Children.Add(curRow);

                if (_weather.Forecast.Count > 0)
                {
                    var fg = new UniformGrid { Columns = Math.Min(7, _weather.Forecast.Count) };
                    for (int i = 0; i < _weather.Forecast.Count; i++)
                    {
                        var d = _weather.Forecast[i];
                        var ds = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, Spacing = 3 };
                        ds.Children.Add(new TextBlock { Text = d.DateLabel, FontSize = Fs(10.5), FontWeight = FontWeight.Bold, Foreground = InkBrush, HorizontalAlignment = HorizontalAlignment.Center });
                        ds.Children.Add(new TextBlock { Text = d.Condition, FontSize = Fs(10), Foreground = MutedBrush, HorizontalAlignment = HorizontalAlignment.Center });
                        ds.Children.Add(new TextBlock { Text = $"{FormatTemp(d.MaxC)} / {FormatTemp(d.MinC)}", FontSize = Fs(10.5), FontWeight = FontWeight.Bold, Foreground = GreenAccent, HorizontalAlignment = HorizontalAlignment.Center });
                        ds.Children.Add(new TextBlock { Text = $"Rain {d.RainChance}%", FontSize = Fs(9.8), Foreground = MutedBrush, HorizontalAlignment = HorizontalAlignment.Center });
                        var dc = MakeCard(ds, 10, CardBrush, 12, liftOnHover: true);
                        dc.Margin = new Thickness(0, 0, i == _weather.Forecast.Count - 1 ? 0 : 6, 0);
                        fg.Children.Add(dc);
                    }
                    wStack.Children.Add(fg);
                }
            }
            stack.Children.Add(MakeCard(wStack, 20, SurfaceVarBrush, 20));

            // Intro Field Checklist Card
            var chk = new StackPanel { Spacing = 8 };
            chk.Children.Add(new TextBlock { Text = Hi ? "खेत के लिए सरल चेकलिस्ट" : "Field-Ready Checklist", FontSize = Fs(16.5), FontWeight = FontWeight.Bold, Foreground = InkBrush });
            var tips = Hi
                ? new[] { "मिट्टी जांच के बाद ही खाद चुनें।", "फसल की अवस्था अनुसार पानी दें।", "पत्तियों और कीट की नियमित जांच करें।" }
                : new[] { "Start with a soil test before applying fertilizers.", "Match watering to crop stage to avoid stress or wastage.", "Inspect leaves early for spots, wilting, or insects." };
            foreach (var t in tips)
            {
                var r = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 9 };
                r.Children.Add(new Border
                {
                    Width = 22, Height = 22, CornerRadius = new CornerRadius(11),
                    Background = new SolidColorBrush(Color.Parse("#DFF3E6")),
                    Child = new TextBlock { Text = "✓", FontSize = 12, FontWeight = FontWeight.ExtraBold, Foreground = new SolidColorBrush(Color.Parse("#124D39")), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
                });
                r.Children.Add(new TextBlock { Text = t, FontSize = Fs(13.3), Foreground = InkBrush, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap });
                chk.Children.Add(r);
            }
            stack.Children.Add(MakeCard(chk, 18, CardBrush, 18, liftOnHover: true));
        }

        private void BuildGuidesHub(StackPanel stack)
        {
            stack.Children.Add(MakeSectionHeading(
                Hi ? "खेती मार्गदर्शन" : "Farming Guides",
                Hi ? "अपना विषय चुनें — हर गाइड का अपना पूरा पेज है।" : "Pick a guide below — each opens its own complete detail page."
            ));
            var items = new[]
            {
                ("guide_crops", "✦", "#E6F4EA", "#124D39", Hi ? "फसल परामर्श" : "Crop Consultation", Hi ? "5 प्रमुख फसलों की बुवाई, मिट्टी, दूरी व रोग जानकारी" : "Sowing, spacing, soil, water & diseases for 5 major crops"),
                ("guide_irrigation", "◈", "#E5F3FB", "#1976D2", Hi ? "सिंचाई प्रबंधन" : "Irrigation Support", Hi ? "ड्रिप और स्प्रिंकलर से पानी बचाने की तकनीक" : "Drip, sprinkler & moisture planning best practices"),
                ("guide_pests", "❋", "#FFF5D9", "#704214", Hi ? "मिट्टी व कीट देखभाल" : "Soil & Pest Care", Hi ? "लाइव खोज, प्रमुख कीट लक्षण और सुरक्षित IPM उपाय" : "Live search, pest symptoms, organic IPM & precautions"),
                ("guide_schemes", "⌂", "#EDE7F6", "#512DA8", Hi ? "सरकारी योजनाएं" : "Government Schemes", Hi ? "PM-KISAN, PMFBY, PM-KUSUM, PMKSY पोर्टल व दस्तावेज" : "Official portals, benefits, docs & application steps")
            };
            foreach (var (target, glyph, bgHex, fgHex, title, desc) in items)
            {
                var row = new DockPanel();
                var go = new Button { Content = Hi ? "खोलें →" : "Open →", Background = GreenDeep, Foreground = Brushes.White, FontWeight = FontWeight.Bold, CornerRadius = new CornerRadius(14), Padding = new Thickness(18, 9) };
                string t = target;
                go.Click += (_, _) => RenderTab(t);
                DockPanel.SetDock(go, Dock.Right);
                row.Children.Add(go);

                var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 14, VerticalAlignment = VerticalAlignment.Center };
                left.Children.Add(MakeIconBadge(glyph, bgHex, fgHex, 48));
                var info = new StackPanel { Spacing = 3, VerticalAlignment = VerticalAlignment.Center };
                info.Children.Add(new TextBlock { Text = title, FontSize = Fs(17), FontWeight = FontWeight.Bold, Foreground = InkBrush });
                info.Children.Add(new TextBlock { Text = desc, FontSize = Fs(12.5), Foreground = MutedBrush, TextWrapping = TextWrapping.Wrap });
                left.Children.Add(info);
                row.Children.Add(left);
                stack.Children.Add(MakeCard(row, 18, CardBrush, 18, liftOnHover: true));
            }
        }

        private Button BackToGuides()
        {
            var b = new Button { Content = Hi ? "← गाइड पर वापस" : "← Back to Guides", CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 7), HorizontalAlignment = HorizontalAlignment.Left };
            b.Click += (_, _) => RenderTab("guides");
            return b;
        }

        private void BuildCropsPage(StackPanel stack)
        {
            stack.Children.Add(BackToGuides());
            foreach (var c in KisaanData.Crops)
            {
                var sp = new StackPanel { Spacing = 5 };
                sp.Children.Add(new TextBlock { Text = Hi ? c.NameHi : c.NameEn, FontSize = Fs(17.5), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
                sp.Children.Add(new TextBlock { Text = $"{(Hi ? "मौसम" : "Season")}: {(Hi ? c.SeasonHi : c.SeasonEn)}  •  {(Hi ? "बुवाई" : "Sowing")}: {(Hi ? c.SowingHi : c.SowingEn)}  •  {(Hi ? "दूरी" : "Spacing")}: {(Hi ? c.SpacingHi : c.SpacingEn)}", FontSize = Fs(12), Foreground = MutedBrush, TextWrapping = TextWrapping.Wrap });
                sp.Children.Add(new TextBlock { Text = $"{(Hi ? "मिट्टी" : "Soil")}: {(Hi ? c.SoilHi : c.SoilEn)}", FontSize = Fs(13), Foreground = InkBrush, TextWrapping = TextWrapping.Wrap });
                sp.Children.Add(new TextBlock { Text = $"{(Hi ? "पानी" : "Water")}: {(Hi ? c.WaterHi : c.WaterEn)}", FontSize = Fs(13), Foreground = InkBrush, TextWrapping = TextWrapping.Wrap });
                foreach (var tip in Hi ? c.TipsHi : c.TipsEn)
                    sp.Children.Add(new TextBlock { Text = "  • " + tip, FontSize = Fs(12.5), Foreground = InkBrush, TextWrapping = TextWrapping.Wrap });
                sp.Children.Add(new TextBlock { Text = $"{(Hi ? "प्रमुख रोग" : "Watch for")}: {string.Join(", ", Hi ? c.DiseasesHi : c.DiseasesEn)}", FontSize = Fs(12), Foreground = GoldBrush, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap });
                stack.Children.Add(MakeCard(sp, 18, CardBrush, 18, liftOnHover: true));
            }
        }

        private void BuildIrrigationGuide(StackPanel stack)
        {
            stack.Children.Add(BackToGuides());
            var sp = new StackPanel { Spacing = 8 };
            sp.Children.Add(new TextBlock { Text = Hi ? "सिंचाई मार्गदर्शन" : "Irrigation Best Practices", FontSize = Fs(19), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
            sp.Children.Add(new TextBlock { Text = Hi ? "• ड्रिप सिंचाई से 50-60% पानी बचता है।\n• स्प्रिंकलर से 35-40% पानी बचता है।\n• गेहूं में पहली सिंचाई CRI चरण (20-25 दिन) पर बहुत महत्वपूर्ण है।\n• खेत के अनुसार पानी गणना के लिए Tools पेज खोलें।" : "• Drip irrigation saves 50-60% water on cotton, vegetables & orchards.\n• Sprinklers save 35-40% water on wheat & mustard.\n• In wheat, the CRI stage irrigation (20-25 days) is critical.\n• Open the Tools page for the interactive water calculator.", FontSize = Fs(14), Foreground = InkBrush, TextWrapping = TextWrapping.Wrap });
            stack.Children.Add(MakeCard(sp, 20, CardBrush, 18, liftOnHover: true));
        }

        private void BuildPestsPage(StackPanel stack)
        {
            stack.Children.Add(BackToGuides());
            var searchBox = new TextBox { Text = _pestSearch, Watermark = Hi ? "फसल या कीट खोजें..." : "Search crop or pest (e.g. Wheat, Rust, Cotton)..." };
            var applyBtn = new Button { Content = Hi ? "खोजें" : "Filter", Background = GreenDeep, Foreground = Brushes.White, CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 7) };
            applyBtn.Click += (_, _) => { _pestSearch = searchBox.Text ?? ""; RenderTab("guide_pests"); };
            var sRow = new DockPanel();
            DockPanel.SetDock(applyBtn, Dock.Right);
            sRow.Children.Add(applyBtn);
            searchBox.Margin = new Thickness(0, 0, 8, 0);
            sRow.Children.Add(searchBox);
            stack.Children.Add(sRow);

            var filtered = KisaanData.Pests.Where(p =>
                string.IsNullOrWhiteSpace(_pestSearch) ||
                p.NameEn.Contains(_pestSearch, StringComparison.OrdinalIgnoreCase) ||
                p.CropEn.Contains(_pestSearch, StringComparison.OrdinalIgnoreCase) ||
                p.NameHi.Contains(_pestSearch, StringComparison.OrdinalIgnoreCase) ||
                p.CropHi.Contains(_pestSearch, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var p in filtered)
            {
                var sp = new StackPanel { Spacing = 4 };
                sp.Children.Add(new TextBlock { Text = $"{(Hi ? p.NameHi : p.NameEn)}  ({(Hi ? p.CropHi : p.CropEn)})", FontSize = Fs(16.5), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
                sp.Children.Add(new TextBlock { Text = $"{(Hi ? "लक्षण" : "Symptoms")}: {(Hi ? p.SymptomsHi : p.SymptomsEn)}", FontSize = Fs(13), Foreground = InkBrush, TextWrapping = TextWrapping.Wrap });
                sp.Children.Add(new TextBlock { Text = $"{(Hi ? "उपाय" : "Care")}: {(Hi ? p.RemedyHi : p.RemedyEn)}", FontSize = Fs(13), Foreground = MutedBrush, TextWrapping = TextWrapping.Wrap });
                sp.Children.Add(new TextBlock { Text = $"{(Hi ? "सावधानी" : "Precaution")}: {(Hi ? p.PrecautionHi : p.PrecautionEn)}", FontSize = Fs(12), Foreground = GoldBrush, TextWrapping = TextWrapping.Wrap });
                stack.Children.Add(MakeCard(sp, 18, CardBrush, 18, liftOnHover: true));
            }
        }

        private void BuildSchemesPage(StackPanel stack)
        {
            stack.Children.Add(BackToGuides());
            foreach (var s in KisaanData.Schemes)
            {
                var sp = new StackPanel { Spacing = 5 };
                sp.Children.Add(new TextBlock { Text = Hi ? s.TitleHi : s.TitleEn, FontSize = Fs(16.5), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
                sp.Children.Add(new TextBlock { Text = Hi ? s.MinistryHi : s.MinistryEn, FontSize = Fs(11.5), Foreground = MutedBrush });
                sp.Children.Add(new TextBlock { Text = Hi ? s.BenefitHi : s.BenefitEn, FontSize = Fs(13), Foreground = InkBrush, TextWrapping = TextWrapping.Wrap });
                sp.Children.Add(new TextBlock { Text = $"{(Hi ? "दस्तावेज़" : "Documents")}: {string.Join(", ", Hi ? s.DocsHi : s.DocsEn)}", FontSize = Fs(12), Foreground = MutedBrush, TextWrapping = TextWrapping.Wrap });
                sp.Children.Add(new TextBlock { Text = $"{(Hi ? "आवेदन" : "How to apply")}: {(Hi ? s.ApplyHi : s.ApplyEn)}", FontSize = Fs(12), Foreground = InkBrush, TextWrapping = TextWrapping.Wrap });
                var btn = new Button { Content = Hi ? "आधिकारिक पोर्टल खोलें →" : "Open Official Portal →", Background = GreenDeep, Foreground = Brushes.White, CornerRadius = new CornerRadius(12), Padding = new Thickness(15, 7), Margin = new Thickness(0, 4, 0, 0) };
                string u = s.PortalUrl;
                btn.Click += (_, _) => OpenUrl(u);
                sp.Children.Add(btn);
                stack.Children.Add(MakeCard(sp, 18, CardBrush, 18, liftOnHover: true));
            }
        }

        private Button BackToTools()
        {
            var b = new Button { Content = Hi ? "← टूल पर वापस" : "← Back to Tools", CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 7), HorizontalAlignment = HorizontalAlignment.Left };
            b.Click += (_, _) => RenderTab("tools");
            return b;
        }

        private void BuildToolsHub(StackPanel stack)
        {
            stack.Children.Add(MakeSectionHeading(
                Hi ? "स्मार्ट खेती टूल (8)" : "Farm Tools (8)",
                Hi ? "कैलकुलेटर, MSP भाव, खर्च/मुनाफ़ा, मिट्टी जांच, डायरी और पात्रता टूल।" : "Interactive calculators, MSP rates, profit tracker, soil helper, diary & scheme finder."
            ));

            var tools = new[]
            {
                ("tool_irrigation", "◈", "#E5F3FB", "#1976D2", Hi ? "सिंचाई KPI कैलकुलेटर" : "Irrigation KPI Planner", Hi ? "दैनिक, साप्ताहिक लीटर और पानी की बचत" : "Daily/weekly liters & water saved %"),
                ("tool_reminders", "◷", "#E6F4EA", "#124D39", Hi ? "ऑफ़लाइन रिमाइंडर" : "Crop Reminders", Hi ? "फसल कार्य जोड़ें, पूरा करें या हटाएं" : "Add, complete & delete field tasks"),
                ("tool_msp", "₹", "#FFF5D9", "#704214", Hi ? "MSP भाव सूची" : "MSP Prices", Hi ? "प्रमुख फसलों का समर्थन मूल्य देखें" : "Reference MSP rates per quintal"),
                ("tool_profit", "▲", "#E8F5E9", "#2E7D32", Hi ? "खर्च और मुनाफ़ा" : "Farm Profit Tracker", Hi ? "आय, खर्च और शुद्ध लाभ का हिसाब" : "Track income, expenses & net profit"),
                ("tool_soil", "❋", "#E6F4EA", "#1B6B4D", Hi ? "मृदा स्वास्थ्य जांच" : "Soil Health Checker", Hi ? "pH और NPK मान दर्ज कर सलाह पाएं" : "Instant pH & NPK quick guidance"),
                ("tool_seed", "✦", "#F3E8FF", "#5B21B6", Hi ? "बीज दर व लागत" : "Seed Rate Calculator", Hi ? "फसल व एकड़ अनुसार बीज किलो और खर्च" : "Estimate kg seed needed & cost (₹)"),
                ("tool_diary", "✎", "#EDE7F6", "#512DA8", Hi ? "खेत डायरी" : "Farm Field Diary", Hi ? "तारीख के साथ ऑफ़लाइन खेत नोट्स रखें" : "Save dated field notes offline"),
                ("tool_scheme_finder", "⌂", "#E3F2FD", "#1565C0", Hi ? "योजना पात्रता खोजक" : "Scheme Eligibility Finder", Hi ? "जानें आपके लिए कौन-सी योजना सही है" : "Match schemes & open official portals")
            };

            var grid = new UniformGrid { Columns = 2 };
            for (int i = 0; i < tools.Length; i++)
            {
                var (target, glyph, bgHex, fgHex, title, desc) = tools[i];
                var row = new DockPanel();
                var go = new Button { Content = Hi ? "खोलें" : "Open", Background = GreenDeep, Foreground = Brushes.White, FontWeight = FontWeight.Bold, CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 7), VerticalAlignment = VerticalAlignment.Center };
                string t = target;
                go.Click += (_, _) => RenderTab(t);
                DockPanel.SetDock(go, Dock.Right);
                row.Children.Add(go);

                var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
                left.Children.Add(MakeIconBadge(glyph, bgHex, fgHex, 44));
                var info = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
                info.Children.Add(new TextBlock { Text = title, FontSize = Fs(14.5), FontWeight = FontWeight.Bold, Foreground = InkBrush, TextWrapping = TextWrapping.Wrap });
                info.Children.Add(new TextBlock { Text = desc, FontSize = Fs(11.5), Foreground = MutedBrush, TextWrapping = TextWrapping.Wrap });
                left.Children.Add(info);
                row.Children.Add(left);

                var card = MakeCard(row, 15, CardBrush, 16, liftOnHover: true);
                card.Margin = new Thickness(0, 0, (i % 2 == 0) ? 10 : 0, 12);
                grid.Children.Add(card);
            }
            stack.Children.Add(grid);
        }

        private void BuildIrrigationTool(StackPanel stack)
        {
            stack.Children.Add(BackToTools());
            var calc = new StackPanel { Spacing = 12 };
            calc.Children.Add(new TextBlock { Text = Hi ? "सिंचाई KPI कैलकुलेटर" : "Irrigation KPI Planner", FontSize = Fs(19), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
            var controls = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
            var cropBox = new ComboBox { ItemsSource = KisaanData.Crops.Select(c => c.NameEn).ToArray(), SelectedIndex = 0, Width = 200 };
            var acresBox = new TextBox { Text = "2", Watermark = "Acres", Width = 95 };
            var methodBox = new ComboBox { ItemsSource = new[] { "Drip", "Sprinkler", "Flood" }, SelectedIndex = 0, Width = 140 };
            controls.Children.Add(cropBox); controls.Children.Add(acresBox); controls.Children.Add(methodBox);
            calc.Children.Add(controls);

            var kpiRow = new UniformGrid { Columns = 3 };
            var dailyTxt = new TextBlock { FontSize = Fs(22), FontWeight = FontWeight.ExtraBold, Foreground = GreenAccent, HorizontalAlignment = HorizontalAlignment.Center };
            var weeklyTxt = new TextBlock { FontSize = Fs(22), FontWeight = FontWeight.ExtraBold, Foreground = GreenAccent, HorizontalAlignment = HorizontalAlignment.Center };
            var savedTxt = new TextBlock { FontSize = Fs(22), FontWeight = FontWeight.ExtraBold, Foreground = GoldBrush, HorizontalAlignment = HorizontalAlignment.Center };
            Border KpiBox(TextBlock val, string label, bool last)
            {
                var p = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
                p.Children.Add(val);
                p.Children.Add(new TextBlock { Text = label, FontSize = Fs(11), Foreground = MutedBrush, HorizontalAlignment = HorizontalAlignment.Center });
                var b = MakeCard(p, 14, SurfaceVarBrush, 14, liftOnHover: true);
                b.Margin = new Thickness(0, 0, last ? 0 : 10, 0);
                return b;
            }
            kpiRow.Children.Add(KpiBox(dailyTxt, Hi ? "दैनिक लीटर" : "Daily Liters", false));
            kpiRow.Children.Add(KpiBox(weeklyTxt, Hi ? "साप्ताहिक लीटर" : "Weekly Liters", false));
            kpiRow.Children.Add(KpiBox(savedTxt, Hi ? "पानी बचत" : "Water Saved", true));
            calc.Children.Add(kpiRow);

            void Compute()
            {
                double.TryParse(acresBox.Text, out double a);
                if (a <= 0) a = 1;
                double baseL = cropBox.SelectedIndex == 1 ? 32000 : (cropBox.SelectedIndex == 4 ? 14000 : 22000);
                double factor = methodBox.SelectedIndex == 0 ? 0.45 : (methodBox.SelectedIndex == 1 ? 0.65 : 1.0);
                double daily = baseL * a * factor;
                int saved = methodBox.SelectedIndex == 0 ? 55 : (methodBox.SelectedIndex == 1 ? 35 : 0);
                dailyTxt.Text = $"{(int)daily:N0} L";
                weeklyTxt.Text = $"{(int)(daily * 7):N0} L";
                savedTxt.Text = $"{saved}%";
            }
            cropBox.SelectionChanged += (_, _) => Compute();
            acresBox.TextChanged += (_, _) => Compute();
            methodBox.SelectionChanged += (_, _) => Compute();
            Compute();
            stack.Children.Add(MakeCard(calc, 22, CardBrush, 18));
        }

        private void BuildRemindersTool(StackPanel stack)
        {
            stack.Children.Add(BackToTools());
            var rem = new StackPanel { Spacing = 10 };
            rem.Children.Add(new TextBlock { Text = Hi ? "ऑफ़लाइन फसल रिमाइंडर" : "Offline Crop Reminders", FontSize = Fs(19), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
            var addRow = new DockPanel();
            var addBtn = new Button { Content = Hi ? "जोड़ें" : "Add", Background = GreenDeep, Foreground = Brushes.White, CornerRadius = new CornerRadius(12), Padding = new Thickness(18, 7) };
            var cropPick = new ComboBox { ItemsSource = KisaanData.Crops.Select(c => c.NameEn).ToArray(), SelectedIndex = 0, Width = 170, Margin = new Thickness(0, 0, 8, 0) };
            var noteBox = new TextBox { Watermark = Hi ? "नया कार्य लिखें..." : "Add reminder task...", Margin = new Thickness(0, 0, 8, 0) };
            DockPanel.SetDock(addBtn, Dock.Right);
            DockPanel.SetDock(cropPick, Dock.Left);
            addRow.Children.Add(addBtn); addRow.Children.Add(cropPick); addRow.Children.Add(noteBox);
            addBtn.Click += (_, _) =>
            {
                if (!string.IsNullOrWhiteSpace(noteBox.Text))
                {
                    _reminders.Add(new CropReminder { Crop = cropPick.SelectedItem as string ?? "General", Title = noteBox.Text.Trim(), DueDate = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd") });
                    CrossStore.SaveReminders(_reminders);
                    RenderTab("tool_reminders");
                }
            };
            rem.Children.Add(addRow);
            if (_reminders.Count == 0)
                rem.Children.Add(new TextBlock { Text = Hi ? "कोई रिमाइंडर नहीं।" : "No reminders saved yet.", Foreground = MutedBrush });
            foreach (var r in _reminders.ToList())
            {
                var rRow = new DockPanel();
                var delBtn = new Button { Content = "✕", Padding = new Thickness(9, 4), CornerRadius = new CornerRadius(8) };
                var item = r;
                delBtn.Click += (_, _) => { _reminders.Remove(item); CrossStore.SaveReminders(_reminders); RenderTab("tool_reminders"); };
                DockPanel.SetDock(delBtn, Dock.Right);
                rRow.Children.Add(delBtn);
                var cb = new CheckBox { IsChecked = item.Done, Content = $"{item.DueDate} — {item.Title} ({item.Crop})", FontSize = Fs(13), Foreground = item.Done ? MutedBrush : InkBrush };
                cb.IsCheckedChanged += (_, _) => { item.Done = cb.IsChecked == true; CrossStore.SaveReminders(_reminders); };
                rRow.Children.Add(cb);
                rem.Children.Add(rRow);
            }
            stack.Children.Add(MakeCard(rem, 22, CardBrush, 18));
        }

        private void BuildMspTool(StackPanel stack)
        {
            stack.Children.Add(BackToTools());
            stack.Children.Add(MakeSectionHeading(
                Hi ? "MSP भाव सूची (संदर्भ)" : "MSP Prices (Reference)",
                Hi ? "वर्तमान सरकारी खरीद भाव की पुष्टि स्थानीय मंडी या पोर्टल से करें।" : "Reference rates per quintal — confirm current procurement rates with your local mandi."
            ));
            foreach (var m in KisaanData.MspRates)
            {
                var row = new DockPanel();
                var price = new TextBlock { Text = m.Rate, FontSize = Fs(17), FontWeight = FontWeight.ExtraBold, Foreground = GreenAccent, VerticalAlignment = VerticalAlignment.Center };
                DockPanel.SetDock(price, Dock.Right);
                row.Children.Add(price);
                var left = new StackPanel { Spacing = 2 };
                left.Children.Add(new TextBlock { Text = Hi ? m.CropHi : m.CropEn, FontSize = Fs(15.5), FontWeight = FontWeight.Bold, Foreground = InkBrush });
                left.Children.Add(new TextBlock { Text = m.Season, FontSize = Fs(11.5), Foreground = MutedBrush });
                row.Children.Add(left);
                stack.Children.Add(MakeCard(row, 15, CardBrush, 14, liftOnHover: true));
            }
        }

        private void BuildProfitTool(StackPanel stack)
        {
            stack.Children.Add(BackToTools());
            double income = _expenses.Where(x => x.IsIncome).Sum(x => x.Amount);
            double cost = _expenses.Where(x => !x.IsIncome).Sum(x => x.Amount);
            double net = income - cost;

            var kpis = new UniformGrid { Columns = 3 };
            Border Box(string val, string lbl, string col, bool last)
            {
                var p = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
                p.Children.Add(new TextBlock { Text = val, FontSize = Fs(21), FontWeight = FontWeight.ExtraBold, Foreground = new SolidColorBrush(Color.Parse(col)), HorizontalAlignment = HorizontalAlignment.Center });
                p.Children.Add(new TextBlock { Text = lbl, FontSize = Fs(11), Foreground = MutedBrush, HorizontalAlignment = HorizontalAlignment.Center });
                var b = MakeCard(p, 14, SurfaceVarBrush, 14, liftOnHover: true);
                b.Margin = new Thickness(0, 0, last ? 0 : 10, 0);
                return b;
            }
            kpis.Children.Add(Box($"₹{income:N0}", Hi ? "कुल आय" : "Total Income", "#2E7D32", false));
            kpis.Children.Add(Box($"₹{cost:N0}", Hi ? "कुल खर्च" : "Total Cost", "#C62828", false));
            kpis.Children.Add(Box($"₹{net:N0}", Hi ? "शुद्ध मुनाफ़ा" : "Net Profit", net >= 0 ? "#1B6B4D" : "#C62828", true));
            stack.Children.Add(kpis);

            var form = new StackPanel { Spacing = 8 };
            form.Children.Add(new TextBlock { Text = Hi ? "नई प्रविष्टि जोड़ें" : "Add Income / Expense", FontSize = Fs(16.5), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
            var descBox = new TextBox { Watermark = Hi ? "विवरण (बीज, खाद, फसल बिक्री)" : "Description (e.g. Seeds, Fertilizer, Crop Sale)" };
            var amtRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
            var amtBox = new TextBox { Watermark = "₹ Amount", Width = 140 };
            var isIncChk = new CheckBox { Content = Hi ? "यह आय (बिक्री) है" : "Is Income (Sale)?", VerticalAlignment = VerticalAlignment.Center };
            var addBtn = new Button { Content = Hi ? "जोड़ें" : "Save Entry", Background = GreenDeep, Foreground = Brushes.White, FontWeight = FontWeight.Bold, CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 7) };
            addBtn.Click += (_, _) =>
            {
                if (!string.IsNullOrWhiteSpace(descBox.Text) && double.TryParse(amtBox.Text, out double amt) && amt > 0)
                {
                    _expenses.Insert(0, new FarmExpense { Title = descBox.Text.Trim(), Amount = amt, IsIncome = isIncChk.IsChecked == true });
                    CrossStore.SaveExpenses(_expenses);
                    RenderTab("tool_profit");
                }
            };
            amtRow.Children.Add(amtBox); amtRow.Children.Add(isIncChk); amtRow.Children.Add(addBtn);
            form.Children.Add(descBox); form.Children.Add(amtRow);
            stack.Children.Add(MakeCard(form, 18, CardBrush, 16));

            if (_expenses.Count > 0)
            {
                var hist = new StackPanel { Spacing = 7 };
                hist.Children.Add(new TextBlock { Text = Hi ? "इतिहास" : "History", FontSize = Fs(15.5), FontWeight = FontWeight.Bold, Foreground = InkBrush });
                foreach (var e in _expenses.ToList())
                {
                    var row = new DockPanel();
                    var del = new Button { Content = "✕", Padding = new Thickness(8, 2), CornerRadius = new CornerRadius(8) };
                    var item = e;
                    del.Click += (_, _) => { _expenses.Remove(item); CrossStore.SaveExpenses(_expenses); RenderTab("tool_profit"); };
                    DockPanel.SetDock(del, Dock.Right);
                    var val = new TextBlock { Text = $"{(e.IsIncome ? "+" : "-")}₹{e.Amount:N0}", FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.Parse(e.IsIncome ? "#2E7D32" : "#C62828")), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
                    DockPanel.SetDock(val, Dock.Right);
                    row.Children.Add(del); row.Children.Add(val);
                    row.Children.Add(new TextBlock { Text = $"{e.Title}  •  {e.Date}", FontSize = Fs(13), Foreground = InkBrush, VerticalAlignment = VerticalAlignment.Center });
                    hist.Children.Add(row);
                }
                stack.Children.Add(MakeCard(hist, 18, CardBrush, 16));
            }
        }

        private void BuildSoilTool(StackPanel stack)
        {
            stack.Children.Add(BackToTools());
            var sp = new StackPanel { Spacing = 10 };
            sp.Children.Add(new TextBlock { Text = Hi ? "मृदा स्वास्थ्य (pH & NPK) सहायक" : "Soil Health (pH & NPK) Checker", FontSize = Fs(19), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
            var grid = new UniformGrid { Columns = 4 };
            var phBox = new TextBox { Text = "6.8", Watermark = "pH (e.g. 6.8)", Margin = new Thickness(0, 0, 8, 0) };
            var nBox = new TextBox { Text = "240", Watermark = "N kg/ha", Margin = new Thickness(0, 0, 8, 0) };
            var pBox = new TextBox { Text = "18", Watermark = "P kg/ha", Margin = new Thickness(0, 0, 8, 0) };
            var kBox = new TextBox { Text = "160", Watermark = "K kg/ha" };
            grid.Children.Add(phBox); grid.Children.Add(nBox); grid.Children.Add(pBox); grid.Children.Add(kBox);
            sp.Children.Add(new TextBlock { Text = "Enter values from your Soil Health Card (pH, Nitrogen, Phosphorus, Potassium):", FontSize = Fs(12.5), Foreground = MutedBrush });
            sp.Children.Add(grid);
            var outTxt = new TextBlock { FontSize = Fs(13.5), Foreground = InkBrush, TextWrapping = TextWrapping.Wrap };
            var checkBtn = new Button { Content = Hi ? "जांचें" : "Analyze Soil", Background = GreenDeep, Foreground = Brushes.White, FontWeight = FontWeight.Bold, CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 7) };
            void Analyze()
            {
                var lines = new List<string>();
                if (double.TryParse(phBox.Text, out double ph))
                {
                    if (ph < 6.0) lines.Add($"• pH {ph:0.0} (Acidic): Consult KVK about lime amendment and organic compost.");
                    else if (ph > 7.8) lines.Add($"• pH {ph:0.0} (Alkaline): Check gypsum and green manure needs with KVK.");
                    else lines.Add($"• pH {ph:0.0} (Ideal): Good neutral range for most Indian field crops!");
                }
                if (double.TryParse(nBox.Text, out double n))
                    lines.Add(n < 280 ? $"• Nitrogen ({n:0}): Low — add balanced organic/basal nitrogen per soil report." : $"• Nitrogen ({n:0}): Adequate/Good — avoid excess urea.");
                if (double.TryParse(pBox.Text, out double p))
                    lines.Add(p < 11 ? $"• Phosphorus ({p:0}): Low — consider basal phosphatic support per crop guide." : $"• Phosphorus ({p:0}): Adequate.");
                if (double.TryParse(kBox.Text, out double k))
                    lines.Add(k < 110 ? $"• Potassium ({k:0}): Low — helps disease resistance & grain quality." : $"• Potassium ({k:0}): Adequate.");
                outTxt.Text = string.Join("\n", lines);
            }
            checkBtn.Click += (_, _) => Analyze();
            Analyze();
            sp.Children.Add(checkBtn);
            sp.Children.Add(MakeCard(outTxt, 14, SurfaceVarBrush, 12));
            stack.Children.Add(MakeCard(sp, 22, CardBrush, 18));
        }

        private void BuildSeedTool(StackPanel stack)
        {
            stack.Children.Add(BackToTools());
            var sp = new StackPanel { Spacing = 12 };
            sp.Children.Add(new TextBlock { Text = Hi ? "बीज दर और लागत कैलकुलेटर" : "Seed Rate & Cost Calculator", FontSize = Fs(19), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
            var rates = new (string Name, double KgPerAcre, double PricePerKg)[]
            {
                ("Wheat (Gehun)", 40, 42),
                ("Paddy / Rice (Dhan)", 10, 85),
                ("Mustard (Sarson)", 2, 160),
                ("Cotton (Hybrid)", 1.5, 900),
                ("Chickpea / Gram", 32, 95),
                ("Maize (Makka)", 8, 220)
            };
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
            var cropBox = new ComboBox { ItemsSource = rates.Select(r => r.Name).ToArray(), SelectedIndex = 0, Width = 200 };
            var acresBox = new TextBox { Text = "2", Watermark = "Acres", Width = 95 };
            row.Children.Add(cropBox); row.Children.Add(acresBox);
            sp.Children.Add(row);

            var kpis = new UniformGrid { Columns = 2 };
            var kgTxt = new TextBlock { FontSize = Fs(24), FontWeight = FontWeight.ExtraBold, Foreground = GreenAccent, HorizontalAlignment = HorizontalAlignment.Center };
            var costTxt = new TextBlock { FontSize = Fs(24), FontWeight = FontWeight.ExtraBold, Foreground = GoldBrush, HorizontalAlignment = HorizontalAlignment.Center };
            kpis.Children.Add(MakeCard(new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, Children = { kgTxt, new TextBlock { Text = Hi ? "अनुमानित बीज (किग्रा)" : "Estimated Seed (kg)", FontSize = Fs(11), Foreground = MutedBrush, HorizontalAlignment = HorizontalAlignment.Center } } }, 16, SurfaceVarBrush, 14, true));
            var cCard = MakeCard(new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, Children = { costTxt, new TextBlock { Text = Hi ? "अनुमानित लागत (₹)" : "Estimated Cost (₹)", FontSize = Fs(11), Foreground = MutedBrush, HorizontalAlignment = HorizontalAlignment.Center } } }, 16, SurfaceVarBrush, 14, true);
            cCard.Margin = new Thickness(10, 0, 0, 0);
            kpis.Children.Add(cCard);
            sp.Children.Add(kpis);
            sp.Children.Add(new TextBlock { Text = Hi ? "नोट: यह सामान्य संदर्भ दर है। प्रमाणित बीज पैकेट व स्थानीय KVK की सलाह मानें।" : "Note: Typical reference rates. Adjust for hybrid seed packets & local KVK advice.", FontSize = Fs(11.5), Foreground = MutedBrush });

            void Calc()
            {
                double.TryParse(acresBox.Text, out double a);
                if (a <= 0) a = 1;
                var r = rates[Math.Max(0, cropBox.SelectedIndex)];
                double kg = r.KgPerAcre * a;
                kgTxt.Text = $"{kg:0.#} kg";
                costTxt.Text = $"₹{(int)(kg * r.PricePerKg):N0}";
            }
            cropBox.SelectionChanged += (_, _) => Calc();
            acresBox.TextChanged += (_, _) => Calc();
            Calc();
            stack.Children.Add(MakeCard(sp, 22, CardBrush, 18));
        }

        private void BuildDiaryTool(StackPanel stack)
        {
            stack.Children.Add(BackToTools());
            var sp = new StackPanel { Spacing = 10 };
            sp.Children.Add(new TextBlock { Text = Hi ? "खेत डायरी (ऑफ़लाइन नोट्स)" : "Farm Field Diary", FontSize = Fs(19), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
            var cropBox = new TextBox { Text = "Wheat", Watermark = Hi ? "फसल" : "Crop", Width = 180, HorizontalAlignment = HorizontalAlignment.Left };
            var noteBox = new TextBox { Watermark = Hi ? "आज का निरीक्षण लिखें..." : "Write today's field observation (moisture, weeds, growth)...", AcceptsReturn = true, Height = 72 };
            var saveBtn = new Button { Content = Hi ? "नोट सेव करें" : "Save Note", Background = GreenDeep, Foreground = Brushes.White, FontWeight = FontWeight.Bold, CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 7) };
            saveBtn.Click += (_, _) =>
            {
                if (!string.IsNullOrWhiteSpace(noteBox.Text))
                {
                    _diary.Insert(0, new FarmDiaryEntry { Crop = string.IsNullOrWhiteSpace(cropBox.Text) ? "Field" : cropBox.Text.Trim(), Note = noteBox.Text.Trim() });
                    CrossStore.SaveDiary(_diary);
                    RenderTab("tool_diary");
                }
            };
            sp.Children.Add(cropBox); sp.Children.Add(noteBox); sp.Children.Add(saveBtn);
            stack.Children.Add(MakeCard(sp, 20, CardBrush, 18));

            foreach (var d in _diary.ToList())
            {
                var row = new DockPanel();
                var del = new Button { Content = "✕", Padding = new Thickness(8, 2), CornerRadius = new CornerRadius(8) };
                var item = d;
                del.Click += (_, _) => { _diary.Remove(item); CrossStore.SaveDiary(_diary); RenderTab("tool_diary"); };
                DockPanel.SetDock(del, Dock.Right);
                row.Children.Add(del);
                var body = new StackPanel { Spacing = 3 };
                body.Children.Add(new TextBlock { Text = $"{d.Date}  •  {d.Crop}", FontSize = Fs(11.5), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
                body.Children.Add(new TextBlock { Text = d.Note, FontSize = Fs(13.3), Foreground = InkBrush, TextWrapping = TextWrapping.Wrap });
                row.Children.Add(body);
                stack.Children.Add(MakeCard(row, 15, CardBrush, 14, liftOnHover: true));
            }
        }

        private void BuildSchemeFinderTool(StackPanel stack)
        {
            stack.Children.Add(BackToTools());
            var sp = new StackPanel { Spacing = 10 };
            sp.Children.Add(new TextBlock { Text = Hi ? "सरकारी योजना पात्रता खोजक" : "Scheme Eligibility Finder", FontSize = Fs(19), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
            var cLand = new CheckBox { Content = Hi ? "मेरे पास कृषि योग्य भूमि है" : "I own cultivable agricultural land", IsChecked = true };
            var cSolar = new CheckBox { Content = Hi ? "सौर जल पंप (Solar Pump) में रुचि" : "Interested in solar water pump subsidy" };
            var cDrip = new CheckBox { Content = Hi ? "ड्रिप / स्प्रिंकलर सिंचाई चाहिए" : "Interested in drip or sprinkler irrigation", IsChecked = true };
            var cSoil = new CheckBox { Content = Hi ? "मिट्टी परीक्षण (Soil Test) कराना है" : "Want soil testing for nutrient plan", IsChecked = true };
            var result = new StackPanel { Spacing = 6 };
            void Update()
            {
                result.Children.Clear();
                if (cLand.IsChecked == true)
                {
                    result.Children.Add(new TextBlock { Text = "• PM-KISAN — ₹6,000/yr direct benefit (pmkisan.gov.in)", FontSize = Fs(13.3), Foreground = InkBrush });
                    result.Children.Add(new TextBlock { Text = "• PMFBY — Crop insurance protection (pmfby.gov.in)", FontSize = Fs(13.3), Foreground = InkBrush });
                }
                if (cSolar.IsChecked == true)
                    result.Children.Add(new TextBlock { Text = "• PM-KUSUM — Subsidized solar pumps (pmkusum.mnre.gov.in)", FontSize = Fs(13.3), Foreground = InkBrush });
                if (cDrip.IsChecked == true)
                    result.Children.Add(new TextBlock { Text = "• PMKSY Per Drop More Crop — 45–55% subsidy (pmksy.gov.in)", FontSize = Fs(13.3), Foreground = InkBrush });
                if (cSoil.IsChecked == true)
                    result.Children.Add(new TextBlock { Text = "• Soil Health Card — 12-parameter soil test (soilhealth.dac.gov.in)", FontSize = Fs(13.3), Foreground = InkBrush });
                if (result.Children.Count == 0)
                    result.Children.Add(new TextBlock { Text = "Select at least one option above to see matching schemes.", Foreground = MutedBrush });
            }
            cLand.IsCheckedChanged += (_, _) => Update();
            cSolar.IsCheckedChanged += (_, _) => Update();
            cDrip.IsCheckedChanged += (_, _) => Update();
            cSoil.IsCheckedChanged += (_, _) => Update();
            Update();
            sp.Children.Add(cLand); sp.Children.Add(cSolar); sp.Children.Add(cDrip); sp.Children.Add(cSoil);
            sp.Children.Add(MakeCard(result, 14, SurfaceVarBrush, 14));
            var viewBtn = new Button { Content = Hi ? "सभी योजनाओं के पोर्टल देखें →" : "Open All Scheme Portals →", Background = GreenDeep, Foreground = Brushes.White, FontWeight = FontWeight.Bold, CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 8) };
            viewBtn.Click += (_, _) => RenderTab("guide_schemes");
            sp.Children.Add(viewBtn);
            stack.Children.Add(MakeCard(sp, 22, CardBrush, 18));
        }

        private void BuildContactPage(StackPanel stack)
        {
            stack.Children.Add(MakeSectionHeading(
                Hi ? "संपर्क और टीम" : "Contact & Team",
                Hi ? "ग्रुप 11 IDT सहायता टीम से जुड़ें या परामर्श अनुरोध भेजें।" : "Meet Group 11 IDT, call or WhatsApp support, or submit a field request."
            ));

            var teamWrap = new WrapPanel { Orientation = Orientation.Horizontal };
            foreach (var m in KisaanData.Team)
            {
                var cardBody = new StackPanel { Width = 156, HorizontalAlignment = HorizontalAlignment.Center, Spacing = 6 };
                var av = MakeCircleAvatar(m.AssetName, 76, m.FocusY);
                av.HorizontalAlignment = HorizontalAlignment.Center;
                cardBody.Children.Add(av);
                cardBody.Children.Add(new TextBlock { Text = m.Name, FontSize = Fs(12.8), FontWeight = FontWeight.Bold, Foreground = InkBrush, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap });
                cardBody.Children.Add(new TextBlock { Text = Hi ? m.RoleHi : m.RoleEn, FontSize = Fs(10.5), Foreground = GreenAccent, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap });
                cardBody.Children.Add(new TextBlock { Text = m.Phone, FontSize = Fs(10.5), Foreground = MutedBrush, HorizontalAlignment = HorizontalAlignment.Center });
                var tc = MakeCard(cardBody, 14, CardBrush, 18, liftOnHover: true);
                tc.Margin = new Thickness(0, 0, 12, 12);
                teamWrap.Children.Add(tc);
            }
            stack.Children.Add(teamWrap);

            var cRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
            var wa = new Button { Content = "WhatsApp Support", Background = GreenDeep, Foreground = Brushes.White, FontWeight = FontWeight.Bold, CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 8) };
            wa.Click += (_, _) => OpenUrl("https://wa.me/918081392456");
            var web = new Button { Content = "Open Website", CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 8) };
            web.Click += (_, _) => OpenUrl("https://kissansathiindia.vercel.app/");
            var mail = new Button { Content = "group11idt@outlook.com", CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 8) };
            mail.Click += (_, _) => OpenUrl("mailto:group11idt@outlook.com");
            cRow.Children.Add(wa); cRow.Children.Add(web); cRow.Children.Add(mail);
            stack.Children.Add(MakeCard(cRow, 14, SurfaceVarBrush, 16));

            var form = new StackPanel { Spacing = 9 };
            form.Children.Add(new TextBlock { Text = Hi ? "विशेषज्ञ परामर्श अनुरोध" : "Send Expert Consultation Request", FontSize = Fs(17), FontWeight = FontWeight.Bold, Foreground = GreenAccent });
            var fName = new TextBox { Watermark = Hi ? "पूरा नाम *" : "Full Name *" };
            var fPhone = new TextBox { Watermark = Hi ? "मोबाइल नंबर *" : "Phone Number *" };
            var fEmail = new TextBox { Watermark = Hi ? "ईमेल (वैकल्पिक)" : "Email (optional)" };
            var fCrop = new TextBox { Watermark = Hi ? "फसल का नाम" : "Crop Name (e.g. Wheat)" };
            var fMsg = new TextBox { Watermark = Hi ? "समस्या लिखें *" : "Describe the field issue *", AcceptsReturn = true, Height = 80 };
            var status = new TextBlock { FontSize = Fs(12.5), Foreground = GreenAccent, TextWrapping = TextWrapping.Wrap };
            var submitBtn = new Button { Content = Hi ? "अनुरोध भेजें →" : "Submit Request →", Background = GoldBrush, Foreground = new SolidColorBrush(Color.Parse("#173B2C")), FontWeight = FontWeight.ExtraBold, CornerRadius = new CornerRadius(999), Padding = new Thickness(20, 9) };
            submitBtn.Click += async (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(fName.Text) || string.IsNullOrWhiteSpace(fPhone.Text) || string.IsNullOrWhiteSpace(fMsg.Text))
                {
                    status.Text = Hi ? "कृपया नाम, फोन और समस्या भरें।" : "Please fill Name, Phone, and Issue.";
                    return;
                }
                submitBtn.IsEnabled = false;
                status.Text = Hi ? "भेजा जा रहा है..." : "Sending...";
                try
                {
                    string id = await CrossServices.SubmitSupportAsync(fName.Text.Trim(), fPhone.Text.Trim(), fEmail.Text?.Trim(), fCrop.Text?.Trim() ?? "", fMsg.Text.Trim());
                    status.Text = $"Sent! Ticket ID: {id}";
                    fMsg.Text = "";
                }
                catch (Exception ex) { status.Text = "Could not send: " + ex.Message; }
                finally { submitBtn.IsEnabled = true; }
            };
            form.Children.Add(fName); form.Children.Add(fPhone); form.Children.Add(fEmail); form.Children.Add(fCrop); form.Children.Add(fMsg); form.Children.Add(submitBtn); form.Children.Add(status);
            stack.Children.Add(MakeCard(form, 20, CardBrush, 18));
        }

        private void BuildSettingsPage(StackPanel stack)
        {
            stack.Children.Add(MakeSectionHeading(
                Hi ? "सेटिंग्स" : "Settings",
                Hi ? "भाषा, डे/नाइट मोड और टेक्स्ट का आकार एक ही जगह से बदलें।" : "Language, Day/Night mode, and text readability in one place."
            ));
            var s = new StackPanel { Spacing = 14 };
            var langChk = new CheckBox { Content = Hi ? "हिंदी भाषा (Hindi)" : "Use Hindi Language (Ctrl+L)", IsChecked = _settings.IsHindi, FontSize = Fs(14) };
            langChk.IsCheckedChanged += (_, _) => { _settings.IsHindi = langChk.IsChecked == true; CrossStore.SaveSettings(_settings); ApplyTheme(); RenderTab("settings"); };
            var darkChk = new CheckBox { Content = Hi ? "डार्क (नाइट) मोड (Ctrl+D)" : "Night (Dark) Mode (Ctrl+D)", IsChecked = _settings.IsDarkMode, FontSize = Fs(14) };
            darkChk.IsCheckedChanged += (_, _) => { _settings.IsDarkMode = darkChk.IsChecked == true; CrossStore.SaveSettings(_settings); ApplyTheme(); RenderTab("settings"); };
            var sizeBox = new ComboBox { ItemsSource = new[] { "Normal (100%)", "Large (115%)", "Extra Large (130%)" }, SelectedIndex = _settings.FontScale >= 1.25 ? 2 : (_settings.FontScale >= 1.1 ? 1 : 0), Width = 230 };
            sizeBox.SelectionChanged += (_, _) => { _settings.FontScale = sizeBox.SelectedIndex == 2 ? 1.3 : (sizeBox.SelectedIndex == 1 ? 1.15 : 1.0); CrossStore.SaveSettings(_settings); RenderTab("settings"); };
            s.Children.Add(langChk);
            s.Children.Add(darkChk);
            s.Children.Add(new TextBlock { Text = Hi ? "टेक्स्ट आकार" : "Text Size", FontSize = Fs(13), Foreground = MutedBrush });
            s.Children.Add(sizeBox);
            stack.Children.Add(MakeCard(s, 22, CardBrush, 18, liftOnHover: true));
        }

        private async System.Threading.Tasks.Task RefreshWeatherAsync(string city)
        {
            try
            {
                _weatherError = "";
                _weather = await CrossServices.FetchWeatherAsync(city);
                ApplyTheme();
            }
            catch (Exception ex) { _weatherError = "Weather unavailable: " + ex.Message; }
            if (_activeTab == "home") RenderTab("home");
        }

        private static void OpenUrl(string url)
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
            catch { }
        }
    }
}
