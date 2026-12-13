using System.Globalization;
using System.Windows.Media;
using MaterialSettings.Presentation;

namespace MaterialSettings.Display;

internal static class ColorContrast
{
    internal static string Hex(Color color) => $"#{color.R:X2}{color.G:X2}{color.B:X2}";

    internal static bool TryParse(string text, out Color color)
    {
        color = default;
        if (text.Length != 7 || text[0] != '#' ||
            !uint.TryParse(text.AsSpan(1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint rgb))
            return false;
        color = Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
        return true;
    }

    internal static double Ratio(Color foreground, Color background)
    {
        double a = Theme.Luminance(foreground), b = Theme.Luminance(background);
        return (Math.Max(a, b) + .05) / (Math.Min(a, b) + .05);
    }

    internal static Color On(Color background) =>
        Ratio(Colors.Black, background) >= Ratio(Colors.White, background) ? Colors.Black : Colors.White;

    internal static string Grade(PanelView ui, double ratio)
    {
        if (ratio >= 7) return ui.T("Meets AAA", "達到 AAA 標準");
        if (ratio >= 4.5) return ui.T("Meets AA", "達到 AA 標準");
        return ui.T("Below AA", "未達 AA 標準");
    }
}
