using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using static MaterialSettings.Display.PanelView;

namespace MaterialSettings.Display;

internal readonly record struct PixelSize(int Width, int Height)
{
    public override string ToString() => $"{Width} × {Height}";
    internal string Aspect
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Height);
            int a = Width, b = Height;
            while (b != 0) (a, b) = (b, a % b);
            return $"{Width / a}:{Height / a}";
        }
    }

    internal long Pixels => (long)Width * Height;
    internal bool SameAspect(PixelSize other) => (long)Width * other.Height == (long)Height * other.Width;
}

internal static class ModeBrowser
{
    internal static FrameworkElement Create(PanelView ui, ScreenInfo screen)
    {
        string title = ui.T("Compare display modes", "比較顯示模式");
        if (screen.Modes.Count == 0)
            return ui.Section(title, Note(ui.T("The driver did not list progressive modes for this orientation.",
                "驅動程式冇列出呢個方向嘅逐行掃描模式。")));

        string sizeLabel = ui.T("Resolution", "解像度");
        string rateLabel = ui.T("Refresh rate", "更新率");
        var sizes = Picker(sizeLabel);
        var rates = Picker(rateLabel);
        AutomationProperties.SetAutomationId(sizes,"DisplayResolutionPreview");
        AutomationProperties.SetAutomationId(rates,"DisplayRatePreview");
        sizes.ItemsSource = screen.Modes.Keys.OrderByDescending(s => s.Pixels)
            .ThenByDescending(s => s.Width).ToArray();
        var graphics = new UniformGrid { Columns = 2 };
        var comparison = Label("");
        var timing = Note("");
        var check = ActionButton(ui.T("Check compatibility", "檢查相容性"));
        var result = Label("");
        AutomationProperties.SetAutomationId(check,"CheckDisplayMode");
        AutomationProperties.SetAutomationId(result,"DisplayModeVerdict");
        AutomationProperties.SetLiveSetting(result, AutomationLiveSetting.Polite);
        int[] frequencies = [];

        void UpdateRate()
        {
            result.Text = timing.Text = "";
            int index = rates.SelectedIndex;
            bool hasRate = index >= 0 && index < frequencies.Length;
            check.IsEnabled = hasRate && screen.OutputSet != null;
            if (!hasRate) return;
            if (screen.OutputSet == null)
                result.Text = ui.T("Windows did not identify the attached monitor. Refresh displays or review the mode in Windows Settings.",
                    "Windows 未能識別連接嘅顯示器。請重新偵測，或者去 Windows 設定查看模式。");
            int hz = frequencies[index];
            timing.Text = ui.T($"At {hz} Hz, refreshes are about {1000d / hz:0.##} ms apart.",
                $"{hz} Hz 即係大約每 {1000d / hz:0.##} 毫秒更新一次。");
        }

        rates.SelectionChanged += (_, _) => UpdateRate();
        sizes.SelectionChanged += (_, _) =>
        {
            if (sizes.SelectedItem is not PixelSize selected) return;
            int preferred = rates.SelectedIndex >= 0 && rates.SelectedIndex < frequencies.Length
                ? frequencies[rates.SelectedIndex] : screen.Rate;
            frequencies = screen.Modes[selected].Reverse().ToArray();
            rates.ItemsSource = frequencies.Select(hz => $"{hz} Hz").ToArray();
            int index = Array.IndexOf(frequencies, preferred);
            if (index < 0) index = Array.IndexOf(frequencies, screen.Rate);
            rates.SelectedIndex = Math.Max(0, index);
            UpdateRate();
            graphics.Children.Clear();
            graphics.Children.Add(Diagram(ui.T("Current", "目前"), screen.Resolution, false));
            graphics.Children.Add(Diagram(ui.T("Preview", "預覽"), selected, true));
            var same = screen.Resolution.SameAspect(selected);
            long change = selected.Pixels - screen.Resolution.Pixels;
            string delta = change.ToString("+#,0;-#,0;0");
            comparison.Text = same
                ? ui.T($"Same aspect ratio · {delta} pixels", $"長寬比相同 · {delta} 像素")
                : ui.T($"Different aspect ratio · {delta} pixels", $"長寬比唔同 · {delta} 像素");
        };

        check.Click += (_, _) =>
        {
            int index = rates.SelectedIndex;
            if (sizes.SelectedItem is not PixelSize selected || index < 0 || index >= frequencies.Length) return;
            int hz = frequencies[index];
            int? code = DisplayInventory.CheckMode(screen, selected, hz);
            string verdict = code switch
            {
                0 => ui.T("The driver accepted this test. The screen has not changed.",
                    "驅動程式接受呢個測試，畫面冇改變。"),
                -2 => ui.T("The driver rejected this mode. Try another combination.",
                    "驅動程式唔支援呢個模式，請試另一個組合。"),
                null => ui.T("The display changed or mode details are incomplete. Refresh displays and try again.",
                    "顯示器已變更或者模式資料唔齊，請重新偵測顯示器再試。"),
                _ => ui.T($"Compatibility is unconfirmed (Windows result {code}). Try another mode.",
                    $"未能確認相容性（Windows 結果 {code}），請試另一個模式。")
            };
            result.Text = $"{selected}  ·  {hz} Hz\n{verdict}";
        };
        if (screen.Modes.ContainsKey(screen.Resolution)) sizes.SelectedItem = screen.Resolution;
        else sizes.SelectedIndex = 0;

        return ui.Section(title, Note(ui.T("Compare progressive modes at the current rotation and pixel depth. Each diagram fits its own frame and shows shape only.",
            "比較目前方向同像素深度支援嘅逐行掃描模式。兩幅圖分開縮放，只表示形狀。")),
            Label(sizeLabel), sizes, Label(rateLabel), rates, graphics, comparison, timing,
            check, result, Note(ui.T("This check never switches modes. Choose and confirm the actual mode in Windows Settings.",
                "檢查唔會切換模式。請喺 Windows 設定揀實際模式同確認畫面。")));
    }

    private static FrameworkElement Diagram(string name, PixelSize size, bool selected)
    {
        var root = new StackPanel { Margin = new Thickness(3, 6, 3, 6) };
        var frame = new Border { Height = 90, CornerRadius = new CornerRadius(10), Padding = new Thickness(9) };
        frame.SetResourceReference(Border.BackgroundProperty, "SubtleBrush");
        var rectangle = new Border { Width = size.Width, Height = size.Height };
        rectangle.SetResourceReference(Border.BackgroundProperty, selected ? "AccentBrush" : "SecondaryBrush");
        frame.Child = new Viewbox { Child = rectangle, Stretch = System.Windows.Media.Stretch.Uniform };
        root.Children.Add(Label(name));
        root.Children.Add(frame);
        root.Children.Add(Label(size.Aspect, 17));
        root.Children.Add(Note(size.ToString()));
        return root;
    }
}
