using MaterialSettings.Platform;

namespace MaterialSettings.Tests;

internal static class RegionFormatChecks
{
    private sealed class Backend : IRegionFormatBackend
    {
        public string Name = "en-CA";
        public string Value = "custom";
        public string Calendar = "1";
        public string GetCalendar(string localeName) => Calendar;
        public int Writes;
        public bool Ignore, NotifyReady = true;
        public string GetLocaleName() => Name;
        public string Read(string localeName, RegionFormatField field) => Value;
        public IReadOnlyList<string> Enumerate(string localeName, RegionFormatField field) => ["a","b","a"];
        public string Preview(string localeName, RegionFormatField field, string value) => "Preview " + value;
        public void Write(string localeName, RegionFormatField field, string value)
        {
            Writes++;
            if (!Ignore) Value=value;
        }
        public bool Notify() => NotifyReady;
    }
    internal static void Run(Action<bool,string> check)
    {
        var data = new Backend();
        var formats = new RegionFormats(data);
        var original = formats.Read(RegionFormatField.ShortDate);
        check(original.Choices.Select(c=>c.Value).SequenceEqual(["custom","a","b"]),"existing override and distinct patterns");
        void Rejected(string candidate,string name)
        {
            bool stopped=false;
            try { formats.Apply(original,candidate); }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException) { stopped=true; }
            check(stopped,name);
        }
        formats.Apply(original,original.Value);
        Rejected("outside","pattern outside the current locale");
        data.Calendar="2";
        Rejected("b","calendar changed without a locale change");
        data.Calendar="1";
        data.Name = "fr-CA";
        Rejected("b","locale changed");
        data.Name = "en-CA"; data.Value = "a";
        Rejected("b","outside value changed");
        check(data.Writes==0,"no write for stale, invalid or unchanged formats");
        data.Value = "custom"; data.Ignore=true;
        Rejected("a","confirmed value differs");
        data.Ignore=false; data.NotifyReady=false;
        var result = formats.Apply(original,"a");
        check(result.Value=="a" && !result.BroadcastAccepted && data.Writes==2,"notify and confirmation reported independently");
        data.Value="0";
        check(formats.Read(RegionFormatField.MeasurementSystem).Choices.Count==2,"two measurement systems");
        check(formats.Read(RegionFormatField.FirstDayOfWeek).Choices.Count==7,"seven start days");
    }
    internal static void LiveReads(Action<bool,string> check)
    {
        foreach(var field in Enum.GetValues<RegionFormatField>())
        {
            var read = RegionFormats.Current.Read(field);
            check(read.Choices.Count!=0 && read.Choices.Any(c=>c.Value==read.Value) &&
                read.Choices.All(c=>!string.IsNullOrEmpty(c.Preview)), "current regional choice represented");
            Console.WriteLine("Region " + field + " choices verified");
        }
    }
}
