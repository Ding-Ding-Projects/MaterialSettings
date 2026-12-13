using Microsoft.Win32;
using Windows.Management.Deployment;

namespace MaterialSettings.Devices;

public enum PermissionChoice { Delegated, Allow, Block, Prompt, Unknown }

public static class PermissionModel
{
    // Only known capabilities can select a registry location.
    public static string? CapabilityFor(string pageId) => pageId switch
    {
        "privacy-location" => "location",
        "privacy-webcam" => "webcam",
        "privacy-microphone" => "microphone",
        "privacy-notifications" => "userNotificationListener",
        "privacy-accountinfo" => "userAccountInformation",
        "privacy-contacts" => "contacts",
        "privacy-calendar" => "appointments",
        "privacy-phonecalls" => "phoneCall",
        "privacy-callhistory" => "phoneCallHistory",
        "privacy-email" => "email",
        "privacy-tasks" => "userDataTasks",
        "privacy-messaging" => "chat",
        "privacy-radios" => "radios",
        "privacy-customdevices" => "bluetoothSync",
        "privacy-appdiagnostics" => "appDiagnostics",
        "privacy-documents" => "documentsLibrary",
        "privacy-downloadsfolder" => "downloadsFolder",
        "privacy-musiclibrary" => "musicLibrary",
        "privacy-pictures" => "picturesLibrary",
        "privacy-videos" => "videosLibrary",
        "privacy-broadfilesystemaccess" => "broadFileSystemAccess",
        "privacy-motion" => "activity",
        "privacy-eyetracker" => "gazeInput",
        "presence" => "humanPresence",
        "privacy-graphicscaptureprogrammatic" => "graphicsCaptureProgrammatic",
        "privacy-graphicscapturewithoutborder" => "graphicsCaptureWithoutBorder",
        _ => null
    };

    public static PermissionChoice Parse(object? value) => value switch
    {
        null => PermissionChoice.Delegated,
        "Allow" => PermissionChoice.Allow,
        "Deny" => PermissionChoice.Block,
        "Prompt" => PermissionChoice.Prompt,
        _ => PermissionChoice.Unknown
    };

    internal static bool IsFamily(string name)
    {
        int split = name.Length - 14;
        return split is >= 3 and <= 50 && name[split] == '_' &&
            name[..split].All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-') &&
            name[(split + 1)..].All(char.IsAsciiLetterOrDigit);
    }
}

internal enum ConsentScope { Package, Desktop, Voice }
internal sealed record ConsentEntry(ConsentScope Scope, string? Label, PermissionChoice Decision);
internal sealed record ConsentSnapshot(bool Available, bool Partial, List<ConsentEntry> Entries);

internal static class ConsentReader
{
    private const string Store = @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\";
    private const string Voice = @"Software\Microsoft\Speech_OneCore\Settings\VoiceActivation\UserPreferenceForAllApps";

    internal static ConsentSnapshot Read(string pageId, CancellationToken cancellation)
    {
        if (pageId == "privacy-voiceactivation")
        {
            using var voice = Registry.CurrentUser.OpenSubKey(Voice, writable: false);
            var decision = voice?.GetValue("AgentActivationEnabled", null, RegistryValueOptions.DoNotExpandEnvironmentNames);
            if (decision == null) return new(false, false, []);
            return new(true, false, [new(ConsentScope.Voice, null, decision switch
            {
                1 => PermissionChoice.Allow,
                0 => PermissionChoice.Block,
                _ => PermissionChoice.Unknown
            })]);
        }

        if (PermissionModel.CapabilityFor(pageId) is not { } capability)
            return new(false, false, []);
        using var root = Registry.CurrentUser.OpenSubKey(Store + capability, writable: false);
        if (root == null) return new(false, false, []);

        List<ConsentEntry> entries = [];
        bool partial = false;
        foreach (string key in root.GetSubKeyNames())
        {
            cancellation.ThrowIfCancellationRequested();
            bool desktop = key.Equals("NonPackaged", StringComparison.OrdinalIgnoreCase);
            if (!desktop && !PermissionModel.IsFamily(key))
            {
                partial = true;
                continue;
            }
            try
            {
                using var record = root.OpenSubKey(key, writable: false);
                if (record == null) { partial = true; continue; }
                var value = record.GetValue("Value", null, RegistryValueOptions.DoNotExpandEnvironmentNames);
                // Never enumerate desktop paths, usage timestamps or activity history.
                entries.Add(new(desktop ? ConsentScope.Desktop : ConsentScope.Package,
                    desktop ? null : DisplayName(key), PermissionModel.Parse(value)));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                partial = true;
            }
        }
        return new(true, partial, entries.OrderBy(e => e.Scope).ThenBy(e => e.Label).ToList());
    }

    private static string? DisplayName(string family)
    {
        try
        {
            var package = new PackageManager().FindPackagesForUser(string.Empty, family).FirstOrDefault();
            string? name = package?.DisplayName;
            if (string.IsNullOrWhiteSpace(name) || name.Length > 128 ||
                name.Equals(family, StringComparison.OrdinalIgnoreCase) ||
                name.Any(c => char.IsControl(c) || c is '/' or '\\' or ':' or '@' or '#')) return null;
            return name;
        }
        catch (Exception)
        {
            // A package may have been removed or its display metadata may be inaccessible.
            return null;
        }
    }
}
