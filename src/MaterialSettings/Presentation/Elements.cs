namespace MaterialSettings.Presentation;

internal static class Elements
{
    public static T Named<T>(this T element, string name, string? id = null) where T : FrameworkElement
    {
        AutomationProperties.SetName(element, name);
        if (id is not null) AutomationProperties.SetAutomationId(element, id);
        return element;
    }

    public static T Paint<T>(this T e, DependencyProperty property, string key) where T : FrameworkElement
    {
        e.SetResourceReference(property, key + "Brush");
        return e;
    }

    public static TextBlock Text(string value, double size = 14, string color = "Ink", bool strong = false) =>
        new TextBlock
        {
            Text = value, FontSize = size, FontWeight = strong ? FontWeights.SemiBold : FontWeights.Normal,
            TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center
        }.Paint(TextBlock.ForegroundProperty, color);

    public static TextBlock Icon(string glyph, double size = 18, string color = "Accent")
    {
        var icon = Text(glyph, size, color);
        icon.FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");
        icon.TextWrapping = TextWrapping.NoWrap;
        icon.HorizontalAlignment = HorizontalAlignment.Center;
        icon.IsHitTestVisible = false;
        AutomationProperties.SetName(icon, string.Empty);
        return icon;
    }

    public static Button Button(string name, Action action, string? style = null, string? id = null)
    {
        var b = new Button { Content = new TextBlock { Text = name, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center } }.Named(name, id);
        if (style != null) b.SetResourceReference(FrameworkElement.StyleProperty, style);
        b.Click += (_, _) => action();
        return b;
    }

    public static Button IconButton(string glyph, string name, Action action, string? id = null)
    {
        var b = Button(name, action, "Ghost", id);
        b.ToolTip = name;
        b.Content = Icon(glyph, 16, "Secondary");
        b.MinWidth = b.MinHeight = 40;
        return b;
    }

    public static Border Card(UIElement element, double padding = 18, string background = "Surface", int radius = 18) =>
        new Border
        {
            Child = element, CornerRadius = new CornerRadius(radius), Padding = new Thickness(padding),
            Margin = new Thickness(0, 0, 0, 12), BorderThickness = new Thickness(1)
        }.Paint(Border.BackgroundProperty, background).Paint(Border.BorderBrushProperty, "Outline");

    public static StackPanel Stack(params UIElement[] children)
    {
        var stack = new StackPanel();
        foreach (var child in children) stack.Children.Add(child);
        return stack;
    }

    public static TextBlock Sub(string title)
    {
        var t = Text(title, 13, "Secondary");
        t.Margin = new Thickness(0, 4, 0, 0);
        return t;
    }

    public static T Space<T>(this T element, double l = 0, double t = 0, double r = 0, double b = 0) where T : FrameworkElement
    {
        element.Margin = new Thickness(l, t, r, b);
        return element;
    }

    public static Grid Columns(UIElement left, UIElement right, bool growLeft = true)
    {
        var g = new Grid();
        g.ColumnDefinitions.Add(new() { Width = growLeft ? new GridLength(1, GridUnitType.Star) : GridLength.Auto });
        g.ColumnDefinitions.Add(new() { Width = growLeft ? GridLength.Auto : new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(right, 1);
        g.Children.Add(left); g.Children.Add(right);
        return g;
    }

    public static FrameworkElement Pair(UIElement left, FrameworkElement right, bool narrow)
    {
        if (narrow)
        {
            right.Margin = new Thickness(0, 10, 0, 0);
            return Stack(left, right);
        }
        right.Margin = new Thickness(18, 0, 0, 0);
        right.VerticalAlignment = VerticalAlignment.Center;
        return Columns(left, right);
    }

    public static Border Separator() => new Border
    {
        Height = 1, Margin = new Thickness(16, 0, 16, 0), IsHitTestVisible = false
    }.Paint(Border.BackgroundProperty, "Outline");

    public static ComboBox Combo(string title, IReadOnlyList<string> options, int index, Action<int>? changed = null)
    {
        var combo = new ComboBox { ItemsSource = options, SelectedIndex = index, MinHeight = 44 }.Named(title);
        if (changed != null) combo.SelectionChanged += (_, _) => { if (combo.SelectedIndex >= 0) changed(combo.SelectedIndex); };
        return combo;
    }

    public static CheckBox Switch(string title, bool value, Action<bool>? changed = null)
    {
        var c = new CheckBox { IsChecked = value }.Named(title);
        c.SetResourceReference(FrameworkElement.StyleProperty, "Switch");
        if (changed != null) c.Click += (_, _) => changed(c.IsChecked == true);
        return c;
    }
}
