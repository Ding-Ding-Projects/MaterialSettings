using System.Text.Json;
using System.Text.RegularExpressions;

namespace MaterialSettings.Core;

public enum Language { English, Cantonese, Bilingual }
public enum Appearance { System, Light, Dark }

public sealed class Preferences
{
    public Language Language { get; set; }
    public Appearance Theme { get; set; }
    public string Accent { get; set; } = "#176746";
    public bool Motion { get; set; } = true;
    public bool Sounds { get; set; } = true;
    public bool Emojis { get; set; } = true;
    public bool Compact { get; set; }
    public bool LowStimulation { get; set; }
    public bool School { get; set; }
    public bool Privacy { get; set; }
    public bool RememberHistory { get; set; } = true;
    public bool Reminders { get; set; } = true;
    public int QuietStart { get; set; } = 22;
    public int QuietEnd { get; set; } = 8;
    public bool QuietEnabled { get; set; }
    public int EnglishTone { get; set; } = 5;
    public int CantoneseTone { get; set; } = 5;
    public int TextPercent { get; set; } = 100;
    public int WizardStep { get; set; }
    public bool SetupComplete { get; set; }
    public string AppName { get; set; } = "Material Settings";
    public List<string> Pins { get; set; } = ["display", "sound", "network-wifi", "bluetooth", "appsfeatures", "windowsupdate"];
    public List<string> Recent { get; set; } = [];
    public List<string> Tabs { get; set; } = ["home"];
    public List<string> LockedTabs { get; set; } = [];
    public string StartPage { get; set; } = "home";
    public int MotionSpeed { get; set; } = 100;
    public Dictionary<string, AnimationOption> Animations { get; set; } = [];
    public bool IsQuiet(int hour) => QuietEnabled && (QuietStart < QuietEnd
        ? hour >= QuietStart && hour < QuietEnd : hour >= QuietStart || hour < QuietEnd);

    public void Remember(string page)
    {
        if (!RememberHistory || School || page == "home") return;
        Recent.Remove(page);
        Recent.Insert(0, page);
        if (Recent.Count > 12) Recent.RemoveRange(12, Recent.Count - 12);
    }

    public void Normalize()
    {
        if (!Enum.IsDefined(Language)) Language = Language.English;
        if (!Enum.IsDefined(Theme)) Theme = Appearance.System;
        if (!Regex.IsMatch(Accent ?? "", "^#[0-9a-fA-F]{6}$")) Accent = "#176746";
        TextPercent = Math.Clamp(TextPercent, 85, 150);
        MotionSpeed = Math.Clamp(MotionSpeed, 30, 250);
        WizardStep = Math.Clamp(WizardStep, 0, 2);
        QuietStart = Math.Clamp(QuietStart, 0, 23);
        QuietEnd = Math.Clamp(QuietEnd, 0, 23);
        EnglishTone = Math.Clamp(EnglishTone, 1, 5);
        CantoneseTone = Math.Clamp(CantoneseTone, 1, 5);
        if (string.IsNullOrWhiteSpace(AppName) || AppName.Length > 40 || AppName.Any(char.IsControl)) AppName = "Material Settings";
        Pins = Ids(Pins, 250);
        Recent = RememberHistory && !School ? Ids(Recent, 12) : [];
        Tabs = Ids(Tabs, 250);
        if (Tabs.Count == 0) Tabs.Add("home");
        LockedTabs = Ids(LockedTabs, 250).Where(Tabs.Contains).ToList();
        StartPage = Ids([StartPage], 1).FirstOrDefault() ?? "home";
        Animations = (Animations ?? []).Where(x => x.Value is not null && AnimationOption.Kinds.Contains(x.Key))
            .ToDictionary(x => x.Key, x => x.Value.Bounded());
    }

    private static List<string> Ids(List<string>? raw, int max) =>
        (raw ?? []).Where(x => !string.IsNullOrEmpty(x) && x.Length <= 90 && x.All(c => char.IsAsciiLetterOrDigit(c) || c == '-'))
            .Distinct(StringComparer.Ordinal).Take(max).ToList();
}

public sealed record AnimationOption(bool Enabled = true, int Duration = 180, int Delay = 0, int Distance = 10,
    int Scale = 100, int Stagger = 15, string Easing = "Standard")
{
    public static readonly string[] Kinds = ["Page", "Rows", "Cards", "Dialog", "Menu", "Sheet", "Tooltip", "Toast", "Switch",
        "Chart", "Progress", "Pulse", "Tab", "Hover", "Shine"];
    public AnimationOption Bounded() => new(Enabled, Math.Clamp(Duration, 30, 2000), Math.Clamp(Delay, 0, 1000),
        Math.Clamp(Distance, 0, 64), Math.Clamp(Scale, 70, 125), Math.Clamp(Stagger, 0, 150),
        Easing is "Linear" or "Spring" or "Emphasized" ? Easing : "Standard");
}

public sealed class PreferenceStore(string folder)
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, MaxDepth = 12 };
    public string Folder { get; } = Path.GetFullPath(folder);
    private string FileName => Path.Combine(Folder, "preferences.json");
    public string? Warning { get; private set; }

    public Preferences Load()
    {
        foreach (var path in new[] { FileName, FileName + ".bak" })
        {
            if (!File.Exists(path)) continue;
            try
            {
                if (new FileInfo(path).Length > 1_048_576) throw new InvalidDataException();
                var result = JsonSerializer.Deserialize<Preferences>(File.ReadAllBytes(path), Options) ?? throw new JsonException();
                result.Normalize();
                if (path != FileName) Warning = "backup";
                return result;
            }
            catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException or InvalidDataException)
            {
                Warning = "defaults";
            }
        }
        return new();
    }

    public bool Save(Preferences settings)
    {
        settings.Normalize();
        var temp = FileName + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllBytes(temp, JsonSerializer.SerializeToUtf8Bytes(settings, Options));
            if (File.Exists(FileName)) File.Replace(temp, FileName, Warning is null ? FileName + ".bak" : null);
            else File.Move(temp, FileName);
            Warning = null;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Warning = "save";
            return false;
        }
        finally
        {
            try { File.Delete(temp); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }
}
