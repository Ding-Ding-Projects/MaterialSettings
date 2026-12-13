using System.Globalization;

namespace MaterialSettings;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var start = StartOptions.Read(e.Args);
        var store = new PreferenceStore(start.Profile);
        var preferences = store.Load();
        var wording = new PersonalWording(store.Folder);
        bool valid = wording.Restore();
        Theme.Apply(preferences);
        var shell = new MainWindow(store, preferences, wording, start);
        MainWindow = shell;
        shell.Show();
        shell.InitializeWorkspace(valid);
    }
}

public sealed record StartOptions(string Profile, string? Page, bool ReadOnly)
{
    public static StartOptions Read(IReadOnlyList<string> args)
    {
        var profile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DingDingProjects", "MaterialSettings");
        string? page = null;
        bool inspect = args.Contains("--read-only");
        for (var i = 0; i + 1 < args.Count; i++)
        {
            if (args[i] == "--page") page = args[++i];
            else if (args[i] == "--test-profile" && Guid.TryParseExact(args[++i], "N", out Guid id))
            {
                // Test profiles cannot select arbitrary paths or write real device settings.
                profile = Path.Combine(profile, "Verification", id.ToString("N", CultureInfo.InvariantCulture));
                inspect = true;
            }
        }
        return new(profile, page, inspect);
    }
}
