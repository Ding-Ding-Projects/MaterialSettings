using System.Diagnostics;
using System.Text.RegularExpressions;
using MaterialSettings.Catalog;
using MaterialSettings.Platform;

namespace MaterialSettings.Core;

public record Destination(string Id, string Category, string Title, string Cantonese, string Glyph,
    string? Parent = null, string? Target = null, string Summary = "", string SummaryCantonese = "", string Keywords = "")
{
    public bool Section => Category == Id;
    public string Name(LanguageService text) => text.Get(Title, Cantonese);
    public string Description(LanguageService text) => text.Get(Summary, SummaryCantonese);
}

public static class DirectoryIndex
{
    public static readonly Destination Home = new("home", "home", "Home", "首頁", "\uE80F", Keywords: "recent pins dashboard");
    public static readonly Destination Options = new("preferences", "preferences", "Preferences", "程式偏好", "\uE713",
        Keywords: "settings appearance theme language accent setup privacy sound motion personal wording import vocabulary json preferences 廣東話 語言 顏色");
    public static readonly Destination Guide = new("guide", "guide", "Help & shortcuts", "說明與快捷鍵", "\uE897",
        Keywords: "help keyboard how to guide about version instructions docs tour 教學");
    public static readonly Destination All = new("all", "all", "All settings", "所有設定", "\uE8A9", Keywords: "index catalog pages browse");
    public static readonly IReadOnlyList<Destination> Sections = [
        Home, ..SettingsCatalog.Categories.Select(c => new Destination(c.Id, c.Id, c.Title, c.Cantonese, c.Glyph, Target: c.Route))
    ];
    public static readonly IReadOnlyDictionary<string, Destination> Routes = new List<Destination>(Sections)
        .Concat([Options, Guide, All])
        .Concat(SettingsCatalog.Pages.Select(p => new Destination(p.Id, p.CategoryId, p.Title, p.Cantonese,
            p.Glyph, p.ParentId ?? p.CategoryId, p.Route ?? p.Id, p.Summary, p.SummaryCantonese, p.Keywords)))
        .ToDictionary(d => d.Id, StringComparer.Ordinal);

    public static Destination Resolve(string? id) => id != null && Routes.TryGetValue(id, out var page) ? page : Home;
    public static IEnumerable<Destination> Children(string id) => Routes.Values.Where(x => x.Parent == id);
    public static IEnumerable<Destination> Trail(Destination page)
    {
        var pages = new Stack<Destination>();
        while (page.Parent is { } id && Routes.TryGetValue(id, out page!) && pages.Count < 12) pages.Push(page);
        return pages;
    }

    public static Uri? SafeLink(string id)
    {
        if (!Routes.TryGetValue(id, out var entry) || entry.Target is not { } suffix ||
            !Regex.IsMatch(suffix, @"\A[a-z0-9-]{1,90}\z", RegexOptions.CultureInvariant) ||
            suffix.StartsWith("signinoptions-launch", StringComparison.Ordinal) ||
            suffix is "windowsupdate-action" or "windowsupdate-seekerondemand" or "workplace-repairtoken"
                or "windowsinsider-optin" or "mobile-devices-addphone-direct") return null;
        return new Uri("ms-settings:" + suffix, UriKind.Absolute);
    }

    public static bool RequestWindows(string id)
    {
        if (SafeLink(id) is not { } target) return false;
        try { using var request = Process.Start(new ProcessStartInfo(target.OriginalString) { UseShellExecute = true }); return true; }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException)
        { return false; }
    }
}

public sealed class PageHistory
{
    private readonly List<string> _pages = [];
    private int _index = -1;
    public string Current => _index < 0 ? "home" : _pages[_index];
    public bool CanBack => _index > 0;
    public bool CanForward => _index + 1 < _pages.Count;
    public void Visit(string id)
    {
        if (!DirectoryIndex.Routes.ContainsKey(id) || (_index >= 0 && Current == id)) return;
        if (CanForward) _pages.RemoveRange(_index + 1, _pages.Count - _index - 1);
        _pages.Add(id);
        if (_pages.Count > 100) _pages.RemoveAt(0);
        _index = _pages.Count - 1;
    }
    public string Back() { if (CanBack) _index--; return Current; }
    public string Forward() { if (CanForward) _index++; return Current; }
}

public sealed record SearchHit(Destination Page, string? Control, string Name, string Context, string Index);

public static class FindSettings
{
    public static IReadOnlyList<SearchHit> Build(LanguageService text)
    {
        var rows = new List<SearchHit>();
        foreach (var page in DirectoryIndex.Routes.Values)
        {
            string context = string.Join("  ›  ", DirectoryIndex.Trail(page).Select(d => d.Name(text).Replace('\n', ' ')));
            var index = string.Join(" ", page.Title, page.Cantonese, page.Name(text), page.Id, page.Summary,
                page.SummaryCantonese, page.Keywords, context);
            if (SettingGuides.All.TryGetValue(page.Id, out var guidance)) index += " " + guidance.Task + " " + guidance.TaskCantonese;
            rows.Add(new(page, null, page.Name(text), context, index));
            foreach (var setting in DeviceControls.All.Where(x => x.Page == page.Id))
            {
                var title = text.Get(setting.Title, setting.Cantonese);
                rows.Add(new(page, setting.Id, title, page.Name(text),
                    string.Join(" ", title, setting.Title, setting.Cantonese, setting.Help, setting.HelpCantonese, page.Title)));
            }
        }
        return rows;
    }

    public static IReadOnlyList<SearchHit> Search(IEnumerable<SearchHit> rows, string query, PatternOptions mode)
    {
        if (query.Length > 384) throw new ArgumentException("The query is too long.");
        if (mode.Enabled)
        {
            var expression = mode.Compile(query);
            var watch = Stopwatch.StartNew();
            var matches = new List<SearchHit>();
            foreach (var row in rows)
            {
                if (watch.ElapsedMilliseconds > 220) throw new RegexMatchTimeoutException();
                if (expression.IsMatch(row.Name) || expression.IsMatch(row.Index)) matches.Add(row);
            }
            return matches;
        }
        var words = query.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var comparison = mode.CaseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        int Rank(SearchHit row) => row.Name.Equals(query, comparison) ? 0 :
            row.Name.StartsWith(query, comparison) ? 1 : row.Name.Contains(query, comparison) ? 2 :
            row.Page.Id.Equals(query, comparison) ? 3 : 4;
        return rows.Where(row => words.All(w => row.Index.Contains(w, comparison))).OrderBy(Rank).ToList();
    }
}

public sealed record PatternOptions(bool Enabled = false, bool CaseSensitive = false, bool Multiline = false, bool Singleline = false)
{
    public Regex Compile(string pattern)
    {
        if (pattern.Length > 384) throw new ArgumentException("The pattern is too long.");
        RegexOptions flags = RegexOptions.CultureInvariant;
        if (!CaseSensitive) flags |= RegexOptions.IgnoreCase;
        if (Multiline) flags |= RegexOptions.Multiline;
        if (Singleline) flags |= RegexOptions.Singleline;
        return new Regex(pattern, flags, TimeSpan.FromMilliseconds(35));
    }
}
