using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using MaterialSettings.Presentation;
using static MaterialSettings.Display.PanelView;

namespace MaterialSettings.Display;

internal static class FilterPreview
{
    internal enum Effect { Warm, Grayscale, Invert, InvertedGray }

    internal static Color Transform(Color source, Effect effect, double amount)
    {
        byte gray = (byte)Math.Round(source.R * .2126 + source.G * .7152 + source.B * .0722);
        byte inverseGray = (byte)(255 - gray);
        Color filtered = effect switch
        {
            Effect.Warm => Color.FromRgb(source.R, (byte)Math.Round(source.G * .78), (byte)Math.Round(source.B * .48)),
            Effect.Grayscale => Color.FromRgb(gray, gray, gray),
            Effect.Invert => Color.FromRgb((byte)(255 - source.R), (byte)(255 - source.G), (byte)(255 - source.B)),
            Effect.InvertedGray => Color.FromRgb(inverseGray, inverseGray, inverseGray),
            _ => source
        };
        return Theme.Blend(source, filtered, Math.Clamp(amount, 0, 1));
    }

    internal static FrameworkElement Create(PanelView ui, bool night)
    {
        var filters = Picker(ui.T("Example filter", "示範篩選效果"));
        filters.ItemsSource = new[] { ui.T("Grayscale", "灰階"), ui.T("Inverted", "反轉色彩"),
            ui.T("Inverted grayscale", "反轉灰階") };
        filters.SelectedIndex = 0;
        AutomationProperties.SetAutomationId(filters,"FilterType");
        var strength = new Slider
        {
            Minimum = 0, Maximum = 100, Value = night ? 60 : 100,
            SmallChange = 1, LargeChange = 10, TickFrequency = 1, IsSnapToTickEnabled = true,
            MinHeight = 48, Margin = new Thickness(6, 0, 6, 0)
        };
        var title = night ? ui.T("Example warmth", "示範暖色強度") : ui.T("Example strength", "示範強度");
        AutomationProperties.SetName(strength, title);
        var reading = Label("");
        var comparison = new UniformGrid { Columns = ui.Narrow ? 1 : 2 };
        var original = Picture(ui.T("Original", "原圖"), out var originalImage);
        var adjusted = Picture(ui.T("Preview", "預覽"), out var previewImage);
        AutomationProperties.SetAutomationId(strength,"FilterStrength");
        originalImage.Source = Landscape(Effect.Warm, 0);
        comparison.Children.Add(original);
        comparison.Children.Add(adjusted);
        string description = ui.T("Sunset over water with six color samples", "海邊日落同六個顏色樣本");
        AutomationProperties.SetName(originalImage, description);
        AutomationProperties.SetName(previewImage, description);
        var reset = ActionButton(ui.T("Reset preview", "重設預覽"));
        var value = Note("");
        void Redraw()
        {
            Effect effect = night ? Effect.Warm : filters.SelectedIndex switch
            {
                1 => Effect.Invert, 2 => Effect.InvertedGray, _ => Effect.Grayscale
            };
            double amount = strength.Value / 100;
            reading.Text = $"{title}  ·  {strength.Value:0}%";
            previewImage.Source = Landscape(effect, amount);
            var originalColor = Color.FromRgb(76, 158, 218);
            string before = ColorContrast.Hex(originalColor);
            string after = ColorContrast.Hex(Transform(originalColor, effect, amount));
            value.Text = ui.T($"Blue sample · {before} → {after}", $"藍色樣本 · {before} → {after}");
        }
        strength.ValueChanged += (_, _) => Redraw();
        filters.SelectionChanged += (_, _) => Redraw();
        reset.Click += (_, _) =>
        {
            filters.SelectedIndex = 0;
        AutomationProperties.SetAutomationId(filters,"FilterType");
            strength.Value = night ? 60 : 100;
        };
        Redraw();
        var controls = new StackPanel();
        if (!night)
        {
            controls.Children.Add(Label(ui.T("Example filter", "示範篩選效果")));
            controls.Children.Add(filters);
        }
        controls.Children.Add(reading);
        controls.Children.Add(strength);
        return ui.Section(night ? ui.T("Compare warm tones", "比較暖色效果") : ui.T("Compare color filters", "比較色彩篩選效果"),
            Note(ui.T("Only the illustration changes. This is an approximation. Windows Settings controls the actual display.",
                "只會改變插圖，效果只供參考。請喺 Windows 設定調校實際顯示效果。")),
            controls, comparison, value, reset);
    }

    private static StackPanel Picture(string text, out Image image)
    {
        var panel = new StackPanel { Margin = new Thickness(4) };
        image = new Image { Stretch = Stretch.Uniform, MaxHeight = 208 };
        panel.Children.Add(Label(text));
        panel.Children.Add(image);
        return panel;
    }

    private static DrawingImage Landscape(Effect effect, double amount)
    {
        Color Tone(byte r, byte g, byte b) => Transform(Color.FromRgb(r, g, b), effect, amount);
        Brush Paint(byte r, byte g, byte b) => new SolidColorBrush(Tone(r, g, b));
        var drawing = new DrawingGroup();
        using (var dc = drawing.Open())
        {
            dc.PushClip(new RectangleGeometry(new Rect(0, 0, 300, 156), 12, 12));
            var sky = new LinearGradientBrush(Tone(79, 148, 204), Tone(255, 211, 161), 90);
            dc.DrawRectangle(sky, null, new Rect(0, 0, 300, 100));
            dc.DrawEllipse(Paint(255, 240, 173), null, new Point(205, 56), 28, 28);
            dc.DrawGeometry(Paint(83, 116, 124), null,
                Geometry.Parse("M0,68 Q40,27 90,66 T182,79 Q243,47 300,84 L300,104 L0,104 Z"));
            dc.DrawRectangle(new LinearGradientBrush(Tone(62, 149, 173), Tone(27, 96, 124), 90),
                null, new Rect(0, 93, 300, 63));
            dc.DrawGeometry(Paint(25, 79, 72), null,
                Geometry.Parse("M0,46 Q64,51 100,93 L165,109 L0,121 Z M300,57 Q265,69 230,102 L300,108 Z"));
            for (int i = 0; i < 5; ++i)
                dc.DrawRoundedRectangle(Paint(250, 216, 145), null,
                    new Rect(189 + i * 2, 98 + i * 9, 30 - i * 4, 2), 1, 1);
            dc.Pop();
            Brush[] samples = [Paint(214, 62, 69), Paint(240, 152, 48), Paint(249, 221, 95),
                Paint(52, 170, 103), Paint(76, 158, 218), Paint(142, 94, 202)];
            for (int i = 0; i < samples.Length; ++i)
                dc.DrawRoundedRectangle(samples[i], null, new Rect(50 * i, 164, 46, 20), 5, 5);
        }
        var image = new DrawingImage(drawing);
        image.Freeze();
        return image;
    }
}
