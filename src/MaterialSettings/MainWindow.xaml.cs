using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Automation.Peers;
using System.Windows.Media.Animation;
using System.Windows.Shell;
using MaterialSettings.Platform;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow : Window
{
    private readonly PreferenceStore _store;
    private readonly Preferences _prefs;
    private readonly PersonalWording _wording;
    private readonly LanguageService _language;
    private readonly StartOptions _start;
    private readonly SettingTransaction _device;
    private readonly PageHistory _history = new();
    private readonly Dictionary<string, double> _scroll = [];
    private readonly Dictionary<string, FrameworkElement> _focusTargets = [];
    private readonly DispatcherTimer _noticeTimer = new() { Interval = TimeSpan.FromSeconds(5) };
    private readonly DispatcherTimer _layoutTimer = new() { Interval = TimeSpan.FromMilliseconds(120) };
    private readonly DispatcherTimer _reminder = new() { Interval = TimeSpan.FromHours(3) };
    private readonly DispatcherTimer _celebration = new() { Interval = TimeSpan.FromSeconds(3) };
    private readonly List<Func<Task>> _refresh = [];
    private IReadOnlyList<SearchHit> _index = [];
    private string _page = "home";
    private string? _layer;
    private IInputElement? _opener;
    private int _layout = -1;
    private bool _ready, _rendering;
    private bool _narrow;
    private bool _compactRail;
    private bool _drawer;
    private bool _setup;
    private bool Private => _prefs.Privacy || _prefs.School || _start.ReadOnly;
    private bool Motion => _prefs.Motion && !_prefs.LowStimulation && SystemParameters.ClientAreaAnimation;
    private string T(string english, string cantonese) => _language.Get(english, cantonese);
    private Destination Current => DirectoryIndex.Resolve(_page);
    private double TextScale => _prefs.TextPercent / 100d;
    private string VersionLabel
    {
        get
        {
            var assembly = typeof(App).Assembly;
            var version = assembly.GetName().Version?.ToString(3);
            var stamp = assembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key == "Updated")?.Value;
            string suffix = DateTimeOffset.TryParse(stamp, out var instant) ? LocalTime.Format(instant) : T("Date unavailable","暫無日期");
            return $"v{version}   ·   {suffix}";
        }
    }

    public MainWindow(PreferenceStore store, Preferences preferences, PersonalWording wording, StartOptions options)
    {
        _store = store;
        _prefs = preferences;
        _wording = wording;
        _language = new(preferences, wording);
        _start = options;
        _device = new(options.ReadOnly);
        InitializeComponent();
        Width = Math.Min(Width, SystemParameters.WorkArea.Width * .94);
        Height = Math.Min(Height, SystemParameters.WorkArea.Height * .94);
        BackButton.Click += (_, _) => Travel(false);
        NextButton.Click += (_, _) => Travel(true);
        MenuButton.Click += (_, _) => ShowNavigation();
        MinimizeButton.Click += (_, _) => SystemCommands.MinimizeWindow(this);
        MaximizeButton.Click += (_, _) => ToggleMaximize();
        CloseButton.Click += (_, _) => Close();
        StateChanged += (_, _) => UpdateCaption();
        Dismiss.Click += (_, _) => HideNotice();
        Layer.MouseLeftButtonDown += (_, e) => { if (e.OriginalSource == Layer) CloseLayer(); };
        SizeChanged += (_, _) => { if (_ready) { _layoutTimer.Stop(); _layoutTimer.Start(); } };
        _layoutTimer.Tick += (_, _) => { _layoutTimer.Stop(); LayoutShell(false); };
        _noticeTimer.Tick += (_, _) => HideNotice();
        _celebration.Tick += (_, _) => { _celebration.Stop(); Celebration.Visibility = Visibility.Collapsed; };
        _reminder.Tick += (_, _) =>
        {
            if (_prefs.Reminders && !_prefs.IsQuiet(LocalTime.Now.Hour) && !_prefs.LowStimulation)
                Notify(T("Did you clean the mess yet? Your brother's expectations are sky high. Even an atom growing wrong will start a war!",
                    "執好嘢未？你兄弟要求高到上天，連一粒原子生錯咗都會開戰！"));
        };
        PreviewKeyDown += OnShortcut;
        MouseDown += (_, e) =>
        {
            if (e.ChangedButton is MouseButton.XButton1 or MouseButton.XButton2)
            { Travel(e.ChangedButton == MouseButton.XButton2); e.Handled = true; }
        };
        Activated += async (_, _) => { if (_ready && !_setup) await RefreshValues(); };
        PreviewDragOver += OnDragOver;
        PreviewDrop += OnDrop;
        SearchInput.TextChanged += (_, _) => SearchChanged();
        SearchInput.PreviewKeyDown += SearchKeys;
        SearchInput.GotKeyboardFocus += (_, _) => SearchContainer.Paint(Border.BorderBrushProperty, "Accent");
        SearchInput.LostKeyboardFocus += (_, _) => SearchContainer.Paint(Border.BorderBrushProperty, "Outline");
        ClearSearch.Click += (_, _) => { ResetSearch(); SearchInput.Focus(); };
        PatternButton.Click += (_, _) => OpenPatternBuilder();
        _reminder.Start();
        Closed += (_, _) => { _reminder.Stop(); _noticeTimer.Stop(); _layoutTimer.Stop(); _celebration.Stop(); };
    }

    public void InitializeWorkspace(bool wordingValid)
    {
        _ready = true;
        _setup = !_prefs.SetupComplete;
        _page = DirectoryIndex.Resolve(_start.Page ?? _prefs.StartPage).Id;
        _history.Visit(_page);
        _prefs.Pins.RemoveAll(id => !DirectoryIndex.Routes.ContainsKey(id));
        _prefs.Tabs.RemoveAll(id => !DirectoryIndex.Routes.ContainsKey(id));
        _prefs.Recent.RemoveAll(id => !DirectoryIndex.Routes.ContainsKey(id));
        LayoutShell(true);
        if (!wordingValid) Notify(T("Saved wording is invalid. Original text is active.","已儲存嘅詞語資料無效，已經用返原文。"));
        else if (_store.Warning != null) Notify(_store.Warning == "backup" ? T("Preferences recovered from the last backup.","已經由上次備份還原偏好。")
            : T("Preferences could not be read. Defaults are active.","讀唔到偏好，暫時用預設值。"));
    }

    private void UpdateCaption()
    {
        bool max = WindowState == WindowState.Maximized;
        Frame.Margin = max ? new Thickness(8) : new Thickness(0);
        MaximizeButton.Content = max ? "\uE923" : "\uE922";
        Caption(MaximizeButton, max ? T("Restore","還原視窗") : T("Maximize","最大化"));
    }

    private static void Caption(Button button, string text) { button.Named(text); button.ToolTip = text; }
    private void ToggleMaximize()
    {
        if (WindowState == WindowState.Maximized) SystemCommands.RestoreWindow(this);
        else SystemCommands.MaximizeWindow(this);
    }

    private void LayoutShell(bool force)
    {
        var width = Math.Max(340, ActualWidth - Frame.Margin.Left * 2);
        var usable = width / Math.Max(1, TextScale);
        bool drawer = usable < 720, compact = usable < 960 && !drawer;
        double rail = _setup || drawer ? 0 : compact ? 84 : 254 * TextScale;
        bool narrow = (width - rail - (drawer ? 32 : 68)) / TextScale < 650;
        int bucket = (drawer ? 1 : compact ? 2 : 4) | (narrow ? 8 : 0) | (width < 500 ? 16 : 0) | (width < 1050 ? 32 : 0);
        SearchContainer.SetValue(Grid.RowProperty, drawer ? 1 : 0);
        SearchContainer.Width = drawer ? Math.Max(180, width - 32) : Math.Min(460, width - (width < 1050 ? 380 : 582));
        SearchContainer.Margin = drawer ? new Thickness(12, 0, 12, 10) : new Thickness(0);
        Sheet.MaxHeight = Math.Max(100, ActualHeight - TitleStrip.ActualHeight - 30);
        Sheet.MaxWidth = Math.Max(260, width - 28);
        if (!force && bucket == _layout) return;
        _layout = bucket; _narrow = narrow; _drawer = drawer; _compactRail = compact;
        RailWidth.Width = new GridLength(rail);
        Rail.Visibility = rail == 0 ? Visibility.Collapsed : Visibility.Visible;
        MenuButton.Visibility = drawer && !_setup ? Visibility.Visible : Visibility.Collapsed;
        ProductName.Visibility = width >= 1050 || drawer && width >= 520 ? Visibility.Visible : Visibility.Collapsed;
        Brand.Visibility = width < 500 ? Visibility.Collapsed : Visibility.Visible;
        NextButton.Visibility = width < 500 || _setup ? Visibility.Collapsed : Visibility.Visible;
        BackButton.Visibility = _setup ? Visibility.Collapsed : Visibility.Visible;
        TabBar.Visibility = _setup ? Visibility.Collapsed : Visibility.Visible;
        SearchContainer.Visibility = _setup ? Visibility.Collapsed : Visibility.Visible;
        PageFrame.CornerRadius = drawer || _setup ? new CornerRadius(0) : new CornerRadius(24,0,0,0);
        PageArea.Margin = drawer ? new Thickness(16, 12, 16, 36) : new Thickness(32, 14, 32, 40);
        PageContent.LayoutTransform = Rail.LayoutTransform = new ScaleTransform(TextScale, TextScale);
        if (_layer != null) CloseLayer(false);
        ReloadLabels();
        Render(true);
    }

    private void ReloadLabels()
    {
        Title = ProductName.Text = _prefs.AppName;
        ProductName.ToolTip = Title;
        Caption(BackButton, T("Back (Alt+Left)","上一頁 (Alt+Left)"));
        Caption(NextButton, T("Forward (Alt+Right)","下一頁 (Alt+Right)"));
        Caption(MenuButton, T("Navigation","導覽"));
        Caption(CloseButton, T("Close","關閉"));
        Caption(MinimizeButton, T("Minimize","最小化"));
        Caption(Dismiss, T("Dismiss","收起"));
        Caption(ClearSearch, T("Clear search","清除搜尋"));
        Caption(PatternButton, T("Pattern builder","規則運算式工具"));
        UpdateCaption();
        SearchHint.Text = T("Find a setting","搵設定").Replace("\n","  ·  ");
        SearchInput.Named(SearchHint.Text);
        _index = FindSettings.Build(_language);
        if (!_setup) BuildRail();
    }

    private void Navigate(string id, string? controlId = null, bool remember = true)
    {
        if (_setup || !DirectoryIndex.Routes.TryGetValue(id, out var destination)) return;
        _scroll[_page] = BodyScroll.VerticalOffset;
        CloseLayer(false);
        ResetSearch();
        _page = id;
        _history.Visit(id);
        if (remember && !destination.Section && !_start.ReadOnly) { _prefs.Remember(id); Save(); }
        Render(false);
        FocusPage(controlId);
    }

    private void Travel(bool forward)
    {
        if (_layer != null) { CloseLayer(); return; }
        if (_setup || !(forward ? _history.CanForward : _history.CanBack)) return;
        string old = _page;
        _scroll[old] = BodyScroll.VerticalOffset;
        _page = forward ? _history.Forward() : _history.Back();
        ResetSearch(); Render(false); FocusPage(old);
    }

    private void FocusPage(string? target)
    {
        Dispatcher.InvokeAsync(() =>
        {
            if (target != null && _focusTargets.TryGetValue(target, out var item))
            { item.Focus(); item.BringIntoView(); }
            else if (_focusTargets.TryGetValue("heading", out var heading)) heading.Focus();
        }, DispatcherPriority.Loaded);
    }

    private void Render(bool keepScroll)
    {
        if (!_ready || _rendering) return;
        _rendering = true;
        try
        {
            double y = keepScroll ? BodyScroll.VerticalOffset : _scroll.GetValueOrDefault(_page);
            _refresh.Clear();
            _focusTargets.Clear();
            PageContent.Children.Clear();
            BackButton.IsEnabled = _history.CanBack;
            NextButton.IsEnabled = _history.CanForward;
            if (_setup) BuildSetup();
            else
            {
                SelectRail();
                BuildTabs();
                switch (_page)
                {
                    case "home": BuildHome(); break;
                    case "preferences": BuildPreferences(); break;
                    case "guide": BuildGuide(); break;
                    case "all": BuildAll(); break;
                    default: if (Current.Section) BuildSection(Current); else BuildDetail(Current); break;
                }
            }
            BodyScroll.ScrollToVerticalOffset(y);
            if (!keepScroll && Motion) Animate(PageContent, "Page");
        }
        finally { _rendering = false; }
    }

    private void Animate(FrameworkElement element, string kind)
    {
        var style = _prefs.Animations.GetValueOrDefault(kind) ?? new AnimationOption();
        if (!Motion || !style.Enabled) return;
        var duration = TimeSpan.FromMilliseconds(style.Duration * 100d / _prefs.MotionSpeed);
        IEasingFunction easing = style.Easing switch
        {
            "Emphasized" => new QuarticEase { EasingMode = EasingMode.EaseOut },
            "Spring" => new BackEase { Amplitude = .25, EasingMode = EasingMode.EaseOut },
            "Linear" => new LinearEase(),
            _ => new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        var transform = new TranslateTransform();
        element.RenderTransform = transform;
        var drop = new DoubleAnimation(style.Distance, 0, duration)
            { EasingFunction = easing, BeginTime = TimeSpan.FromMilliseconds(style.Delay), FillBehavior = FillBehavior.Stop };
        transform.BeginAnimation(TranslateTransform.YProperty, drop);
        element.BeginAnimation(OpacityProperty, new DoubleAnimation(.5, 1, duration) { FillBehavior = FillBehavior.Stop });
    }

    private sealed class LinearEase : EasingFunctionBase
    {
        protected override double EaseInCore(double normalizedTime) => normalizedTime;
        protected override Freezable CreateInstanceCore() => new LinearEase();
    }

    private async Task RefreshValues()
    {
        var jobs = _refresh.ToArray();
        foreach (var refresh in jobs)
            if (_refresh.Contains(refresh)) await refresh();
    }

    private bool Save()
    {
        if (_store.Save(_prefs)) return true;
        Notify(T("Could not save preferences. Check folder permissions and try again.","儲存唔到偏好。請檢查資料夾權限再試。"));
        return false;
    }

    private void Consumed(bool theme = false)
    {
        if (_rendering) return;
        Save();
        if (theme) Theme.Apply(_prefs);
        LayoutShell(true);
    }

    private void Notify(string message)
    {
        Notice.Text = message;
        Toast.Visibility = Visibility.Visible;
        Animate(Toast, "Toast");
        UIElementAutomationPeer.FromElement(Notice)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        _noticeTimer.Stop(); _noticeTimer.Start();
    }

    private void HideNotice() { _noticeTimer.Stop(); Toast.Visibility = Visibility.Collapsed; }
}
