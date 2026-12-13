using MaterialSettings.Platform;

namespace MaterialSettings.Core;

public static class DeviceControls
{
    // A few detailed destinations expose the same underlying controls as their
    // parent or a related category. Share the provider and its verification.
    private static readonly IReadOnlyDictionary<string,string[]> Related = new Dictionary<string,string[]>
    {
        ["sound-defaultoutputproperties"] = ["output-volume","output-mute"],
        ["sound-defaultinputproperties"] = ["microphone-level","microphone-mute"],
        ["notifications"] = ["visual-notification-duration"],
        ["accessibility-sticky-keys"] = ["keyboard-sticky-keys"],
        ["accessibility-filter-keys"] = ["keyboard-filter-keys"],
        ["fonts"] = ["visual-font-smoothing","text-cleartype-contrast"],
        ["mouse-scrolling"] = ["mouse-wheel-lines","mouse-wheel-characters"]
    };

    public static IEnumerable<SystemSetting> ForPage(string id)
    {
        Related.TryGetValue(id, out var linked);
        return All.Where(c=>c.Page==id || (linked?.Contains(c.Id)==true));
    }

    public static IReadOnlyList<SystemSetting> All { get; } = [.. SystemSettings.All, .. PowerSettings.All, .. AdditionalSettings.All];
}
