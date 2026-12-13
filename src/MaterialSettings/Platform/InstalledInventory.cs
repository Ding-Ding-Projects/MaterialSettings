using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using Windows.ApplicationModel;
using Windows.Management.Deployment;

namespace MaterialSettings.Platform;

public sealed record InstalledAppInfo(string Name, string Publisher, string Version, string FamilyName);
public sealed record InstalledUpdateInfo(string Title, DateTimeOffset? Date, string Result, int Operation);

public static partial class InstalledInventory
{
    public static IReadOnlyList<InstalledAppInfo> Apps()
    {
        try
        {
            var manager = new PackageManager();
            var families = new Dictionary<string, (Version Version, InstalledAppInfo App)>(StringComparer.OrdinalIgnoreCase);
            foreach (Package package in manager.FindPackagesForUserWithPackageTypes(string.Empty, PackageTypes.Main))
            {
                PackageId id = package.Id;
                string familyName = id.FamilyName;
                if (!IsSafeFamilyName(familyName))
                    continue;

                PackageVersion nativeVersion = id.Version;
                var version = new Version(nativeVersion.Major, nativeVersion.Minor, nativeVersion.Build, nativeVersion.Revision);
                if (families.TryGetValue(familyName, out var existing) && existing.Version >= version)
                    continue;

                string name = ReadPackageText(() => package.DisplayName, id.Name);
                string publisher = ReadPackageText(() => package.PublisherDisplayName, "");
                families[familyName] = (version, new InstalledAppInfo(name, publisher, version.ToString(), familyName));
            }

            return Array.AsReadOnly(families.Values.Select(x => x.App)
                .OrderBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(x => x.FamilyName, StringComparer.OrdinalIgnoreCase)
                .ToArray());
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException(
                $"Windows did not allow the current-user package inventory to be read (0x{exception.HResult:X8}).");
        }
    }

    public static bool OpenAppSettings(InstalledAppInfo item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!IsSafeFamilyName(item.FamilyName))
            return false;

        try
        {
            var manager = new PackageManager();
            Package? package = manager
                .FindPackagesForUserWithPackageTypes(string.Empty, item.FamilyName, PackageTypes.Main)
                .FirstOrDefault(candidate => string.Equals(candidate.Id.FamilyName, item.FamilyName,
                    StringComparison.OrdinalIgnoreCase));
            if (package is null)
                return false;

            string familyName = package.Id.FamilyName;
            if (!IsSafeFamilyName(familyName))
                return false;

            const string settingsUri = "ms-settings:appsfeatures-app?";
            using Process? process = Process.Start(new ProcessStartInfo(settingsUri + familyName)
            {
                UseShellExecute = true
            });
            return true;
        }
        catch (Exception exception) when (exception is Win32Exception or COMException or
            UnauthorizedAccessException or InvalidOperationException)
        {
            return false;
        }
    }

    private static string ReadPackageText(Func<string> read, string fallback)
    {
        try
        {
            string value = read();
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
            return fallback;
        }
    }

    private static bool IsSafeFamilyName(string? familyName)
    {
        if (familyName is null || familyName.Length is < 17 or > 64)
            return false;

        int separator = familyName.Length - 14;
        if (familyName[separator] != '_')
            return false;

        // The Windows package name may use ASCII letters, digits, periods and dashes.
        foreach (char character in familyName.AsSpan(0, separator))
        {
            if (!char.IsAsciiLetterOrDigit(character) && character is not ('.' or '-'))
                return false;
        }

        const string publisherAlphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
        foreach (char character in familyName.AsSpan(separator + 1))
        {
            if (!char.IsAsciiLetterOrDigit(character) || !publisherAlphabet.Contains(char.ToUpperInvariant(character)))
                return false;
        }

        return true;
    }
}
