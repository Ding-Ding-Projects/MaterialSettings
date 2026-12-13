namespace MaterialSettings.Core;

public sealed class LanguageService(Preferences settings, PersonalWording wording)
{
    public string Get(string english, string cantonese)
    {
        string Render(string s) => settings.School ? s : wording.Apply(s);
        return settings.Language switch
        {
            Language.Cantonese => Render(cantonese),
            Language.Bilingual when english != cantonese => Render(english) + "\n" + Render(cantonese),
            _ => Render(english)
        };
    }

    public string Playful(string[] english, string[] cantonese) =>
        Get(english[settings.School ? 0 : settings.EnglishTone - 1],
            cantonese[settings.School ? 0 : settings.CantoneseTone - 1]);
}

public static class LocalTime
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
    public static DateTimeOffset Now => TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, Zone);
    public static string Format(DateTimeOffset time, bool seconds = true)
    {
        var local = TimeZoneInfo.ConvertTime(time, Zone);
        return local.ToString(seconds ? "yyyy-MM-dd HH:mm:ss" : "yyyy-MM-dd HH:mm",
            System.Globalization.CultureInfo.InvariantCulture) + (Zone.IsDaylightSavingTime(time) ? " EDT" : " EST");
    }
}
