using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using Windows.UI.ViewManagement;
using static MaterialSettings.Display.PanelView;
using static MaterialSettings.Display.ColorContrast;

namespace MaterialSettings.Display;

internal static class ColorPreview
{
    private sealed record Pair(string Name, Color Text, Color Surface);

    private static Color[] WindowsShades()
    {
        try
        {
            var settings = new UISettings();
            UIColorType[] tones = [UIColorType.AccentDark3, UIColorType.AccentDark2, UIColorType.AccentDark1,
                UIColorType.Accent, UIColorType.AccentLight1, UIColorType.AccentLight2, UIColorType.AccentLight3];
            return tones.Select(tone =>
            {
                var color = settings.GetColorValue(tone);
                return Color.FromRgb(color.R, color.G, color.B);
            }).ToArray();
        }
        catch (Exception) { return []; }
    }

    private static Button Copy(PanelView ui, string title, Func<string> value)
    {
        var button = ActionButton(title);
        button.Click += (_, _) =>
        {
            if (ui.Private || !TryParse(value(), out var color)) return;
            try
            {
                Clipboard.SetText(Hex(color));
                ui.Report(ui.T("Copied the color code.", "已複製色碼。"));
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                ui.Report(ui.T("Clipboard busy. Try again.", "剪貼簿使用中，請再試。"));
            }
        };
        return button;
    }

    internal static FrameworkElement Create(PanelView ui, bool contrastPage)
    {
        var page = new StackPanel();
        var tones = WindowsShades();
        bool available = tones.Length == 7;
        var choices = available ? tones : new[] { Colors.SeaGreen, Colors.SteelBlue, Colors.Purple, Colors.Goldenrod };
        var current = available ? Hex(tones[3]) : null;
        var accentLabel = ui.T("Preview accent · #RRGGBB", "預覽輔色 · #RRGGBB");
        var accent = Input(accentLabel, 32);
        AutomationProperties.SetAutomationId(accent, "PreviewAccent");
        accent.Text = current ?? Hex(choices[0]);
        var swatches = new WrapPanel { Margin = new Thickness(0, 4, 0, 4) };
        var chips = new List<(Color Color, Button Button)>();
        foreach (var shade in choices.Distinct())
        {
            string code = Hex(shade);
            var chip = ActionButton(ui.T($"Preview {code}", $"預覽 {code}"));
            chip.Background = new SolidColorBrush(shade);
            chip.Foreground = new SolidColorBrush(On(shade));
            chip.ToolTip = code;
            chip.Padding = new Thickness(2);
            chip.Margin = new Thickness(0, 2, 6, 2);
            chip.Width = 48;
            chip.FontSize = 19;
            chip.Click += (_, _) => accent.Text = code;
            chips.Add((shade, chip));
            swatches.Children.Add(chip);
        }

        var readout = new StackPanel();
        if (contrastPage)
            readout.Children.Add(Note(SystemParameters.HighContrast
                ? ui.T("Windows high contrast is on.", "Windows 高對比模式已開啟。")
                : ui.T("Windows high contrast is off.", "Windows 高對比模式已關閉。")));
        readout.Children.Add(Label(current == null
            ? ui.T("Windows accent unavailable. Using sample colors.", "未能讀取 Windows 輔色，以下係示範色。")
            : ui.T($"Windows accent  ·  {current}", $"Windows 輔色  ·  {current}"), 16));
        if (current != null && !ui.Private)
            readout.Children.Add(Copy(ui, ui.T("Copy Windows accent", "複製 Windows 輔色"), () => current));
        readout.Children.Add(Note(ui.T("Choose a shade or enter a color. Only the example below changes.",
            "揀一款色調或者輸入色碼，只會改變下面嘅範例。")));
        readout.Children.Add(swatches);
        readout.Children.Add(Label(accentLabel));
        readout.Children.Add(accent);
        var copy = Copy(ui, ui.T("Copy preview accent", "複製預覽輔色"), () => accent.Text);
        if (!ui.Private) readout.Children.Add(copy);

        Pair[] pairs =
        [
            new(ui.T("Light", "淺色"), Color.FromRgb(25, 35, 31), Colors.White),
            new(ui.T("Dark", "深色"), Color.FromRgb(230, 238, 232), Color.FromRgb(25, 34, 30)),
            new(ui.T("Black on white", "白底黑字"), Colors.Black, Colors.White),
            new(ui.T("Yellow on black", "黑底黃字"), Colors.Yellow, Colors.Black),
            new(ui.T("Windows colors", "Windows 色彩"), SystemColors.WindowTextColor, SystemColors.WindowColor)
        ];
        var pairLabel = ui.T("Text and background", "文字同背景");
        var preset = Picker(pairLabel);
        preset.ItemsSource = pairs.Select(p => p.Name).Append(ui.T("Custom", "自訂")).ToArray();
        preset.SelectedIndex = contrastPage ? 4 : 0;
        string foregroundLabel = ui.T("Text · #RRGGBB", "文字 · #RRGGBB");
        string surfaceLabel = ui.T("Background · #RRGGBB", "背景 · #RRGGBB");
        var foreground = Input(foregroundLabel, 32);
        var surface = Input(surfaceLabel, 32);
        var custom = new StackPanel();
        custom.Children.Add(Label(foregroundLabel));
        custom.Children.Add(foreground);
        custom.Children.Add(Label(surfaceLabel));
        custom.Children.Add(surface);
        var example = new StackPanel();
        var status = Note("");
        AutomationProperties.SetAutomationId(status, "PreviewStatus");
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);

        void Render()
        {
            example.Children.Clear();
            bool validAccent = TryParse(accent.Text, out var highlight);
            copy.IsEnabled = validAccent;
            foreach (var (color, button) in chips)
            {
                bool selected = validAccent && highlight == color;
                button.Content = selected ? "✓" : "";
                string hex = Hex(color);
                AutomationProperties.SetName(button, selected ? ui.T($"Selected {hex}", $"已揀 {hex}")
                    : ui.T($"Preview {hex}", $"預覽 {hex}"));
            }
            if (!validAccent || !TryParse(foreground.Text, out var text) || !TryParse(surface.Text, out var paper))
            {
                status.Text = ui.T("Each color needs # followed by six hexadecimal digits.",
                    "每個色碼都要用 # 開頭，再輸入六位十六進制數字。");
                return;
            }
            status.Text = ui.T($"Text {Hex(text)}   ·   Background {Hex(paper)}",
                $"文字 {Hex(text)}   ·   背景 {Hex(paper)}");
            var onAccent = On(highlight);
            example.Children.Add(Sample(ui, text, paper, highlight, onAccent));
            example.Children.Add(Score(ui, ui.T("Body text", "內文"), text, paper));
            example.Children.Add(Score(ui, ui.T("Link", "連結"), highlight, paper));
            example.Children.Add(Score(ui, ui.T("Selected text", "選取文字"), onAccent, highlight));
        }
        bool loading = false;
        void ChangePair()
        {
            bool manual = preset.SelectedIndex == pairs.Length;
            custom.Visibility = manual ? Visibility.Visible : Visibility.Collapsed;
            if (!manual && preset.SelectedIndex >= 0)
            {
                loading = true;
                foreground.Text = Hex(pairs[preset.SelectedIndex].Text);
                surface.Text = Hex(pairs[preset.SelectedIndex].Surface);
                loading = false;
            }
            Render();
        }
        preset.SelectionChanged += (_, _) => ChangePair();
        accent.TextChanged += (_, _) => Render();
        foreground.TextChanged += (_, _) => { if (!loading) Render(); };
        surface.TextChanged += (_, _) => { if (!loading) Render(); };
        ChangePair();
        page.Children.Add(ui.Section(ui.T("Accent preview", "輔色預覽"), readout));
        var info = Note(ui.T("WCAG 2.2 normal text needs 4.5:1 for AA and 7:1 for AAA. Ratios test these colors only. Windows Settings controls activation.",
            "WCAG 2.2 一般文字嘅 AA 標準係 4.5:1，AAA 係 7:1。呢度只測試配色。請喺 Windows 設定套用主題。"));
        page.Children.Add(ui.Section(ui.T("Compare contrast", "比較對比度"), Label(pairLabel), preset,
            custom, status, example, info));
        return page;
    }

    private static Border Sample(PanelView ui, Color text, Color paper, Color accent, Color onAccent)
    {
        var sample = new StackPanel();
        var body = Label(ui.T("A quiet morning by the harbor", "維港清晨好寧靜"));
        body.Foreground = new SolidColorBrush(text);
        var link = Label(ui.T("Example link", "連結範例"));
        link.TextDecorations = TextDecorations.Underline;
        link.Foreground = new SolidColorBrush(accent);
        var selected = Label(ui.T("Selected text", "選取文字"));
        selected.Foreground = new SolidColorBrush(onAccent);
        sample.Children.Add(body);
        sample.Children.Add(link);
        sample.Children.Add(new Border
        {
            Background = new SolidColorBrush(accent), Child = selected, Padding = new Thickness(8, 2, 8, 2),
            HorizontalAlignment = HorizontalAlignment.Left, CornerRadius = new CornerRadius(6)
        });
        var frame = new Border
        {
            Background = new SolidColorBrush(paper), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12), Child = sample, Padding = new Thickness(14),
            Margin = new Thickness(0, 6, 0, 8)
        };
        frame.SetResourceReference(Border.BorderBrushProperty, "OutlineBrush");
        return frame;
    }

    private static TextBlock Score(PanelView ui, string role, Color foreground, Color background)
    {
        double ratio = Ratio(foreground, background);
        // Truncate the display to avoid rounding a sub-threshold ratio up to a passing value.
        string shown = (Math.Floor(ratio * 100) / 100).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        return Label($"{role}  ·  {Hex(foreground)} / {Hex(background)}    {shown}:1  ·  {Grade(ui, ratio)}", 14);
    }
}
