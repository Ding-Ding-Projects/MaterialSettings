using Microsoft.Win32;

namespace MaterialSettings.Presentation;

internal static class Theme
{
    public static bool Dark { get; private set; }
    private static Color Parse(string hex) => (Color)ColorConverter.ConvertFromString(hex);
    public static Color Blend(Color a, Color b, double fraction)
    {
        byte Part(byte x, byte y) => (byte)Math.Round(x * (1 - fraction) + y * fraction);
        return Color.FromRgb(Part(a.R,b.R),Part(a.G,b.G),Part(a.B,b.B));
    }

    public static double Luminance(Color color)
    {
        static double Channel(byte c) => c <= 10 ? c / 3294.6 : Math.Pow((c / 255d + .055) / 1.055, 2.4);
        return Channel(color.R)*.2126 + Channel(color.G)*.7152 + Channel(color.B)*.0722;
    }

    private static bool SystemDark()
    {
        try { return Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
            "AppsUseLightTheme", 1) is 0; }
        catch (Exception e) when (e is IOException or System.Security.SecurityException or UnauthorizedAccessException)
        { return false; }
    }

    public static void Apply(Preferences options)
    {
        var r = Application.Current.Resources;
        Dark = options.Theme == Appearance.Dark || options.Theme == Appearance.System && SystemDark();
        Color Pick(string light, string dark) => Parse(Dark ? dark : light);
        var surface = Pick("#FFFFFF", "#1E2722");
        var bg = Pick("#F4F7F3", "#111915");
        var ink = Pick("#19231F", "#E6EEE8");
        var primary = Parse(options.Accent);
        if (Dark && options.Accent == "#176746") primary = Parse("#91D6AE");
        // Preserve the chosen hue and bring accent text into a readable range.
        for (int i = 0; i < 24 && (Dark ? Luminance(primary) < .48 : Luminance(primary) > .130); i++)
            primary = Blend(primary, Dark ? Colors.White : Colors.Black, .075);
        void Put(string key, Color value, Color contrast)
        {
            var b = new SolidColorBrush(SystemParameters.HighContrast ? contrast : value);
            b.Freeze();
            r[key + "Brush"] = b;
        }
        Put("Canvas", bg, SystemColors.WindowColor);
        Put("Surface", surface, SystemColors.WindowColor);
        Put("Nav", Pick("#EBF1EB","#17201B"), SystemColors.WindowColor);
        Put("Subtle", Blend(surface, primary, Dark ? .075 : .060), SystemColors.ControlColor);
        Put("Ink", ink, SystemColors.WindowTextColor);
        Put("Secondary", Pick("#506057","#B7C7BD"), SystemColors.WindowTextColor);
        Put("Accent", primary, SystemColors.HighlightColor);
        Put("OnAccent", Dark ? Parse("#0A3823") : Colors.White, SystemColors.HighlightTextColor);
        Put("Tint", Blend(surface, primary, Dark ? .21 : .155), SystemColors.HighlightColor);
        Put("OnTint", Dark ? Pick("#164E34","#D2F6E0") : Blend(primary, Colors.Black, .18), SystemColors.HighlightTextColor);
        Put("Outline", Pick("#D8E2DA","#394940"), SystemColors.WindowTextColor);
        Put("BorderStrong", Pick("#85958C","#9DB0A4"), SystemColors.WindowTextColor);
        Put("Warning", Pick("#A43720","#FFB5A4"), SystemColors.WindowTextColor);
        Put("Track", Pick("#CEDCD3","#53665B"), SystemColors.ControlDarkColor);
        Put("Hover", Blend(surface,primary,Dark ? .15 : .105), SystemColors.ControlColor);
    }
}
