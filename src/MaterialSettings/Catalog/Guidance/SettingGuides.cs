using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MaterialSettings.Catalog;

public sealed record PageGuide(string Task, string TaskCantonese, string Steps, string StepsCantonese,
    string Caveat, string CaveatCantonese);

public static partial class SettingGuides
{
    public static IReadOnlyDictionary<string, PageGuide> All { get; } = Create();

    private static IReadOnlyDictionary<string, PageGuide> Create()
    {
        var guides = new Dictionary<string, PageGuide>(StringComparer.Ordinal);
        AddSystemGuides(guides);
        AddDevicesGuides(guides);
        AddNetworkGuides(guides);
        AddPersonalizationGuides(guides);
        AddAppsGuides(guides);
        AddAccountsGuides(guides);
        AddTimeAndLanguageGuides(guides);
        AddGamingGuides(guides);
        AddAccessibilityGuides(guides);
        AddPrivacyGuides(guides);
        AddWindowsUpdateGuides(guides);
        return new ReadOnlyDictionary<string, PageGuide>(guides);
    }
}
