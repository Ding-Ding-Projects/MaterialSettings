using System.Text.RegularExpressions;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private PatternOptions _mode = new();
    private bool _resetting;
    private readonly DispatcherTimer _searchTimer = new() { Interval = TimeSpan.FromMilliseconds(145) };
    private int _highlight = -1;
    private readonly List<Button> _results = [];

    private void ResetSearch()
    {
        _searchTimer.Stop();
        _resetting = true;
        SearchInput.Clear();
        _resetting = false;
        _results.Clear(); _highlight = -1;
    }

    private void SearchChanged()
    {
        bool empty = string.IsNullOrEmpty(SearchInput.Text);
        ClearSearch.Visibility = empty ? Visibility.Collapsed : Visibility.Visible;
        SearchHint.Visibility = empty ? Visibility.Visible : Visibility.Collapsed;
        if (_resetting || !_ready) return;
        _searchTimer.Stop();
        _searchTimer.Tick -= SearchTick;
        if (!empty) { _searchTimer.Tick += SearchTick; _searchTimer.Start(); }
        else if (_layer == "search") CloseLayer(false);
    }

    private void SearchTick(object? sender, EventArgs e)
    {
        _searchTimer.Stop();
        if (string.IsNullOrWhiteSpace(SearchInput.Text) && !_mode.Enabled) { CloseLayer(false); return; }
        OpenLayer("search", 660);
        _results.Clear(); _highlight = -1;
        try
        {
            var hits = FindSettings.Search(_index, SearchInput.Text, _mode);
            SheetContent.Children.Add(SheetHeader(T($"Search results ({hits.Count})", $"搜尋結果（{hits.Count}）")));
            if (hits.Count == 0) SheetContent.Children.Add(Text(T("Try a setting name, such as display, sound or mouse.",
                "試下輸入設定名，例如顯示器、音效或者滑鼠。"),14,"Secondary").Space(10,6,10,14));
            foreach (var hit in hits)
            {
                var row = ActionRow(hit.Page.Glyph,hit.Name,hit.Context,()=>Navigate(hit.Page.Id,hit.Control));
                row.Named(hit.Name + " " + hit.Context,"SearchResult." + (hit.Control ?? hit.Page.Id));
                AttachDestinationMenu(row,hit.Page);
                SheetContent.Children.Add(row);
                _results.Add(row);
            }
            if (_results.Count > 0) SelectResult(0);
        }
        catch (Exception ex) when (ex is ArgumentException or RegexMatchTimeoutException)
        {
            SheetContent.Children.Add(SheetHeader(T("Check the pattern","請檢查規則運算式")));
            SheetContent.Children.Add(Text(PatternMessage(ex),14,"Warning").Space(8,4,8,14));
        }
    }

    private void SelectResult(int index)
    {
        if (_results.Count == 0) return;
        if (_highlight >= 0) _results[_highlight].Background = Brushes.Transparent;
        _highlight = (index + _results.Count) % _results.Count;
        _results[_highlight].Paint(Control.BackgroundProperty, "Tint");
        _results[_highlight].BringIntoView();
    }

    private void SearchKeys(object sender, KeyEventArgs e)
    {
        if (e.Key is not (Key.Down or Key.Up or Key.Enter)) return;
        if (_searchTimer.IsEnabled) SearchTick(null, EventArgs.Empty);
        if (_layer != "search" || _results.Count == 0) return;
        if (e.Key == Key.Enter && _highlight >= 0) _results[_highlight].RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        else SelectResult(_highlight + (e.Key == Key.Down ? 1 : -1));
        e.Handled = true;
    }

    private string PatternMessage(Exception e) => e switch
    {
        RegexParseException re => T($"Invalid expression at position {re.Offset}. Check the brackets and escapes.",
            $"第 {re.Offset} 個位置有問題。請檢查括號同轉義字元。"),
        RegexMatchTimeoutException => T("This pattern took too long. Narrow the match before trying again.",
            "呢個模式需時太長。請收窄搜尋範圍再試。"),
        _ => T("Use up to 384 characters with valid .NET syntax.","請用有效嘅 .NET 語法，最多 384 個字元。")
    };

    private void OpenPatternBuilder()
    {
        _searchTimer.Stop();
        string query = SearchInput.Text;
        if (_layer == "search") CloseLayer(false);
        OpenLayer("pattern", 610);
        SheetContent.Children.Add(SheetHeader(T("Pattern builder","規則運算式工具")));
        var builder = PatternEditor(query, _mode with { Enabled = true }, (value,mode) =>
        {
            _mode = mode;
            PatternButton.Background = mode.Enabled ? (Brush)FindResource("TintBrush") : Brushes.Transparent;
            CloseLayer(false);
            SearchInput.Text = value; SearchInput.Focus(); SearchInput.CaretIndex = value.Length;
            SearchChanged();
        });
        SheetContent.Children.Add(builder);
        FirstInSheet();
    }

    private FrameworkElement LocalFilter(string hint, Action<Predicate<string>> update)
    {
        var panel = new StackPanel().Space(0,0,0,10);
        var input = new TextBox { MaxLength = 384, ToolTip = hint }.Named(hint);
        var status = Text("",13,"Warning");
        var advanced = new StackPanel();
        var mode = new PatternOptions();
        void Apply()
        {
            try
            {
                status.Text = "";
                string value = input.Text;
                if (mode.Enabled)
                {
                    var regex = mode.Compile(value);
                    var watch = System.Diagnostics.Stopwatch.StartNew();
                    update(x => watch.ElapsedMilliseconds > 300 ? throw new RegexMatchTimeoutException() : regex.IsMatch(x));
                }
                else update(x => x.Contains(value, mode.CaseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception e) when (e is ArgumentException or RegexMatchTimeoutException) { status.Text = PatternMessage(e); }
        }
        input.TextChanged += (_,_) => Apply();
        var toggle = Button(".*",()=>{}).Named(T("Pattern builder","規則運算式工具") + " · " + hint);
        toggle.FontFamily = new FontFamily("Consolas"); toggle.ToolTip = AutomationProperties.GetName(toggle);
        toggle.Click += (_, _) =>
        {
            if (advanced.Children.Count > 0) { advanced.Children.Clear(); input.Focus(); return; }
            advanced.Children.Add(PatternEditor(input.Text,mode with { Enabled = true },(value, chosen) =>
            {
                mode = chosen; input.Text = value; advanced.Children.Clear();
                toggle.Paint(Control.BackgroundProperty,mode.Enabled ? "Tint" : "Subtle");
                Apply(); input.Focus();
            }));
        };
        panel.Children.Add(Text(hint,13,"Secondary").Space(4,0,4,6));
        panel.Children.Add(Columns(input,toggle.Space(6)));
        panel.Children.Add(status); panel.Children.Add(advanced);
        return panel;
    }

    private FrameworkElement PatternEditor(string original, PatternOptions initial, Action<string,PatternOptions> submit)
    {
        var body = new StackPanel().Space(8,2,8,10);
        var pattern = new TextBox { Text = original, MaxLength = 384, FontFamily = new FontFamily("Cascadia Mono, Consolas") }
            .Named(T("Pattern","搜尋模式"),"PatternInput");
        var sample = new TextBox { Text = "Display\nSound\nWindows Update", AcceptsReturn = true, MinHeight = 70,
            MaxHeight = 150, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxLength = 4096 }
            .Named(T("Test text","測試文字"));
        var replacement = new TextBox { Text = "[$&]", MaxLength = 128 }.Named(T("Replacement","取代文字"));
        var output = Text("",13,"Secondary").Space(0,8);
        var preview = Text("",13).Space(0,4,0,12);
        var flags = new WrapPanel();
        CheckBox Flag(string title, bool active)
        {
            var box = new CheckBox { Content = title, IsChecked = active, VerticalContentAlignment = VerticalAlignment.Center,
                MinHeight = 40 }.Paint(Control.ForegroundProperty,"Ink").Space(0,0,16).Named(title);
            flags.Children.Add(box); return box;
        }
        var matchCase = Flag(T("Match case","分大小寫"), initial.CaseSensitive);
        var multi = Flag(T("Multiline","多行模式"), initial.Multiline);
        var single = Flag(T("Dot matches newline","點號包括換行"), initial.Singleline);
        PatternOptions Settings() => new(true,matchCase.IsChecked == true,multi.IsChecked == true,single.IsChecked == true);
        var apply = Button(T("Use pattern","套用模式"), () => submit(pattern.Text, Settings()), "Primary","ApplyPattern");
        void Analyze()
        {
            try
            {
                var regex = Settings().Compile(pattern.Text);
                var matches = regex.Matches(sample.Text).Cast<Match>().Take(101).ToArray();
                var groups = regex.GetGroupNames().Skip(1).ToArray();
                var formatted = matches.Length > 100 ? "100+" : matches.Length.ToString();
                output.Text = T($"Matches: {formatted}   ·   Groups: {groups.Length}", $"符合項目：{formatted}   ·   群組：{groups.Length}");
                output.Paint(TextBlock.ForegroundProperty, "Secondary");
                string value = regex.Replace(sample.Text,replacement.Text,100);
                preview.Text = T("Replacement preview","取代預覽") + "\n" + (value.Length <= 480 ? value : value[..480] + "…");
                apply.IsEnabled = true;
            }
            catch (Exception e) when (e is ArgumentException or RegexMatchTimeoutException)
            {
                output.Text = PatternMessage(e); output.Paint(TextBlock.ForegroundProperty,"Warning");
                preview.Text = ""; apply.IsEnabled = false;
            }
        }
        body.Children.Add(Sub(T($".NET {Environment.Version}  ·  35 ms per match  ·  384 characters",
            $".NET {Environment.Version}  ·  每次配對限 35 毫秒  ·  最多 384 個字元")).Space(0,0,0,10));
        body.Children.Add(pattern); body.Children.Add(flags);
        var pieces = new WrapPanel();
        foreach (var (code,en,zh) in new (string,string,string)[] {
            ("^","Start","開頭"),("$","End","結尾"),(@"\b","Word boundary","字詞邊界"),(@"\d+","Digits","數字"),
            (@"\s+","Whitespace","空白"),(@"\p{L}+","Letters","文字"),(".*","Any text","任意文字"),
            ("(?:a|b)","Alternatives","選項"),("(?<name>.+)","Group","群組"),("[a-z]","Range","範圍"),
            ("{1,3}","Repeat","重複"),("(?=text)","Look ahead","向前查找") })
        {
            var b = Button(code, () =>
            {
                int start = pattern.SelectionStart;
                if (pattern.Text.Length - pattern.SelectionLength + code.Length > pattern.MaxLength) return;
                pattern.SelectedText = code; pattern.CaretIndex = start + code.Length; pattern.Focus();
            }).Space(0,0,6,6);
            b.ToolTip = T(en,zh); b.Named(code + " " + T(en,zh)); b.FontFamily = new FontFamily("Consolas");
            pieces.Children.Add(b);
        }
        body.Children.Add(pieces);
        body.Children.Add(Text(T("Test text","測試文字"),13,"Secondary").Space(0,8,0,5)); body.Children.Add(sample);
        body.Children.Add(Text(T("Replacement","取代文字"),13,"Secondary").Space(0,8,0,5)); body.Children.Add(replacement);
        body.Children.Add(output); body.Children.Add(preview);
        var actions = new WrapPanel();
        actions.Children.Add(apply.Space(0,0,6,4));
        actions.Children.Add(Button(T("Use plain text","用純文字"), () => submit(pattern.Text, new(false, matchCase.IsChecked == true))).Space(0,0,6,4));
        actions.Children.Add(Button(T("Escape text","轉義文字"), () => pattern.Text = Regex.Escape(pattern.Text)));
        body.Children.Add(actions);
        foreach (var input in new[] {pattern, sample, replacement}) input.TextChanged += (_,_) => Analyze();
        foreach (var item in flags.Children.OfType<CheckBox>()) item.Click += (_,_)=>Analyze();
        Analyze();
        return body;
    }
}
