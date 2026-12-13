using System.Text;
using System.Text.Json;

namespace MaterialSettings.Core;

// Never include replacement content or paths in diagnostics, search history or exports.
public sealed class PersonalWording(string folder)
{
    public const int MaxBytes = 256 * 1024;
    private readonly string _cache = Path.Combine(folder, "wording.json");
    private Dictionary<string, string> _entries = new(StringComparer.Ordinal);
    private Dictionary<char, KeyValuePair<string, string>[]> _byFirst = [];
    public bool Loaded { get; private set; }
    public string? Headline => _entries.GetValueOrDefault("private vocabulary");

    public bool Restore()
    {
        if (!File.Exists(_cache)) return true;
        try { Select(Parse(Read(_cache))); return true; }
        catch (Exception e) when (Invalid(e)) { Select(new(), false); return false; }
    }

    public bool Import(string source)
    {
        var temp = _cache + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            if (!string.Equals(Path.GetExtension(source), ".json", StringComparison.OrdinalIgnoreCase)) return false;
            var data = Read(source);
            var entries = Parse(data);
            Directory.CreateDirectory(Path.GetDirectoryName(_cache)!);
            File.WriteAllBytes(temp, data);
            File.Move(temp, _cache, true);
            Select(entries);
            return true;
        }
        catch (Exception e) when (Invalid(e)) { return false; }
        finally { try { File.Delete(temp); } catch (Exception e) when (Invalid(e)) { } }
    }

    public bool Clear()
    {
        try { File.Delete(_cache); Select(new(), false); return true; }
        catch (Exception e) when (Invalid(e)) { return false; }
    }

    private static bool Invalid(Exception e) => e is IOException or UnauthorizedAccessException or JsonException
        or ArgumentException or InvalidDataException or InvalidOperationException or NotSupportedException;

    private static byte[] Read(string path)
    {
        using var stream = File.OpenRead(path);
        if (stream.Length is <= 0 or > MaxBytes) throw new InvalidDataException();
        byte[] data = new byte[stream.Length];
        stream.ReadExactly(data);
        if (stream.ReadByte() != -1) throw new InvalidDataException();
        return data;
    }

    public static Dictionary<string, string> Parse(byte[] data)
    {
        if (data.Length is <= 0 or > MaxBytes) throw new InvalidDataException();
        using var json = JsonDocument.Parse(data, new JsonDocumentOptions { MaxDepth = 8, AllowDuplicateProperties = false });
        var root = json.RootElement;
        if (root.ValueKind != JsonValueKind.Object || root.EnumerateObject().Count() != 2 ||
            !root.TryGetProperty("schemaVersion", out var version) || version.ValueKind != JsonValueKind.Number ||
            !version.TryGetInt32(out int v) || v != 1 ||
            !root.TryGetProperty("entries", out var items) || items.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException();

        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var entry in items.EnumerateObject())
        {
            if (entry.Value.ValueKind != JsonValueKind.String) throw new InvalidDataException();
            string key = entry.Name, value = entry.Value.GetString()!;
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(value)
                || key is "__proto__" or "prototype" or "constructor" || key.Any(char.IsControl)
                || value.Any(char.IsControl) || key.EnumerateRunes().Count() > 160 || value.EnumerateRunes().Count() > 1000
                || !result.TryAdd(key, value)) throw new InvalidDataException();
        }
        return result;
    }

    private void Select(Dictionary<string, string> items, bool loaded = true)
    {
        _entries = items;
        _byFirst = items.GroupBy(x => x.Key[0])
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Key.Length).ToArray());
        Loaded = loaded;
    }

    public string Apply(string original)
    {
        if (!Loaded || original.Length == 0) return original;
        if (_entries.TryGetValue(original, out string? exact)) return exact;
        var result = new StringBuilder();
        for (int i = 0; i < original.Length;)
        {
            int before = i;
            if (_byFirst.TryGetValue(original[i], out var items))
            {
                foreach (var (key, value) in items)
                {
                    int end = i + key.Length;
                    if (end > original.Length || i > 0 && Word(original[i - 1]) && Word(key[0])
                        || end < original.Length && Word(key[^1]) && Word(original[end])
                        || !original.AsSpan(i, key.Length).SequenceEqual(key)) continue;
                    result.Append(value);
                    i = end;
                    break;
                }
            }
            if (before == i) result.Append(original[i++]);
        }
        return result.ToString();
    }

    private static bool Word(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';
}
