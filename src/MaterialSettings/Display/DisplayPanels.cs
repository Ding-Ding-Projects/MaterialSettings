using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

namespace MaterialSettings.Display;

public static class DisplayPanels
{
    public static FrameworkElement? Create(string pageId, Func<string, string, string> text,
        Action<string> notify, bool narrow, bool privacyMode)
    {
        var ui = new PanelView(text, notify, narrow, privacyMode);
        return pageId switch
        {
            "display" or "display-advanced" or "display-multiple" or "display-scale" or "display-hdr"
                => Monitors.Create(ui, pageId),
            "nightlight" or "easeofaccess-colorfilter" => FilterPreview.Create(ui, pageId == "nightlight"),
            "fonts" => FontPreview.Create(ui),
            "background-slideshow" => Slideshow.Create(ui),
            "lockscreen" => BackgroundPanel.Create(ui, true),
            "personalization-start" or "taskbar" or "taskbar-behaviors" or "personalization-textinput"
                or "personalization-touchkeyboard" => ShellPreferences.Create(ui, pageId),
            "personalization-background" => BackgroundPanel.Create(ui),
            "colors" or "colors-accent" or "themes" or "easeofaccess-highcontrast" => Appearance.Create(ui, pageId),
            _ => null
        };
    }
}

internal sealed class PanelView(Func<string, string, string> text,
    Action<string> notify, bool narrow, bool privacy)
{
    public bool Private => privacy;
    public bool Narrow => narrow;
    public string T(string english, string cantonese) => text(english, cantonese);
    public void Report(string message) => notify(message);

    public static TextBlock Label(string value, double size = 15, string brush = "InkBrush")
    {
        var label = new TextBlock
        {
            Text = value, FontSize = size, TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 4, 0, 4)
        };
        label.SetResourceReference(TextBlock.ForegroundProperty, brush);
        return label;
    }

    public static TextBlock Note(string value) => Label(value, 13, "SecondaryBrush");

    public Border Section(string heading, params UIElement[] children)
    {
        var title = Label(heading, 19);
        title.FontWeight = FontWeights.SemiBold;
        var stack = new StackPanel();
        stack.Children.Add(title);
        foreach (var child in children) stack.Children.Add(child);
        var card = new Border
        {
            CornerRadius = new CornerRadius(18), Padding = new Thickness(narrow ? 14 : 20),
            Margin = new Thickness(0, 0, 0, 12), Child = stack
        };
        card.SetResourceReference(Border.BackgroundProperty, "SurfaceBrush");
        return card;
    }

    public static Button ActionButton(string name)
    {
        var button = new Button
        {
            Content = new TextBlock { Text = name, TextWrapping = TextWrapping.Wrap },
            MinHeight = 48, Margin = new Thickness(0, 8, 0, 0)
        };
        AutomationProperties.SetName(button, name);
        return button;
    }

    public static ComboBox Picker(string name)
    {
        var picker = new ComboBox
        {
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            MinHeight = 48, Margin = new Thickness(0, 4, 0, 8)
        };
        AutomationProperties.SetName(picker, name);
        return picker;
    }

    internal static TextBox Input(string name, int maximum)
    {
        var input = new TextBox
        {
            MaxLength = maximum, MinHeight = 48, Padding = new Thickness(10, 8, 10, 8),
            VerticalContentAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 4, 0, 8)
        };
        AutomationProperties.SetName(input, name);
        input.SetResourceReference(Control.BackgroundProperty, "SubtleBrush");
        input.SetResourceReference(Control.ForegroundProperty, "InkBrush");
        input.SetResourceReference(Control.BorderBrushProperty, "OutlineBrush");
        return input;
    }
}
