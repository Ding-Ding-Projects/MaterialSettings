using MaterialSettings.Platform;

namespace MaterialSettings.Core;

public static class DeviceControls
{
    public static IReadOnlyList<SystemSetting> All { get; } = [.. SystemSettings.All, .. PowerSettings.All, .. AdditionalSettings.All];
}
