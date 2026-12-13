using MaterialSettings.Platform;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private void ShowRegionFormats()
    {
        Add(SectionLabel(T("Date, time and measurement formats", "日期、時間同度量格式")));
        Add(Sub(T("Choose a format to preview it. Apply changes the current Windows profile. These examples do not change the clock or time zone.",
            "揀格式可以睇預覽。套用會更改目前 Windows 用戶嘅格式，唔會改動時鐘或者時區。")).Space(0,0,0,14));
        foreach (var field in Enum.GetValues<RegionFormatField>()) Add(RegionFormatCard(field));
    }

    private FrameworkElement RegionFormatCard(RegionFormatField field)
    {
        string title = field switch
        {
            RegionFormatField.ShortDate => T("Short date","短日期"),
            RegionFormatField.ShortTime => T("Short time","短時間"),
            RegionFormatField.FirstDayOfWeek => T("First day of the week","每星期第一日"),
            _ => T("Measurement system","度量衡制度")
        };
        string key = "Region." + field;
        var host = new ContentControl { HorizontalContentAlignment=HorizontalAlignment.Stretch, Focusable=false };
        var message = Sub(T("Reading formats…","讀取緊格式…")).Named(title,key + ".Status");
        AutomationProperties.SetLiveSetting(message, AutomationLiveSetting.Polite);
        var sample = Text("",16,"Ink",true).Space(0,10).Named(title,key + ".Sample");
        var panel = Stack(Text(title,15,"Ink",true), message, host.Space(0,12), sample);
        int sequence = 0;
        bool writing = false;

        async Task LoadData(RegionFormatSnapshot? prior=null, string? next=null)
        {
            if (writing || !panel.IsLoaded) return;
            bool applying = prior != null;
            if (applying && (_start.ReadOnly || next==null || next==prior!.Value)) return;
            int ticket = ++sequence;
            writing = applying;
            bool restoreFocus = host.IsKeyboardFocusWithin;
            host.IsEnabled = false;
            if (applying) message.Text = T("Applying…","套用緊…");
            try
            {
                var service = RegionFormats.Current;
                var state = await Task.Run(() => applying ? service.Apply(prior!,next!) : service.Read(field));
                if (ticket!=sequence || !panel.IsLoaded) return;
                var list = state.Choices;
                int selected = list.ToList().FindIndex(c => c.Value == state.Value);
                if (selected < 0) throw new InvalidOperationException();
                var labels = list.Select(c=>T(c.Label,c.Cantonese)).ToArray();
                void Preview(int index)
                {
                    string detail = index == selected ? T("Current","目前") : T("Preview","預覽");
                    sample.Text = detail + "   ·   " + list[index].Preview;
                    message.Text = T("Current","目前") + "   ·   " + labels[selected];
                    AutomationProperties.SetName(sample,sample.Text);
                    AutomationProperties.SetName(message,message.Text);
                }
                var editor = PendingChoice.Create(key,selected,title,labels,T("Apply","套用"),Preview,
                    index=>LoadData(state,list[index].Value),_narrow);
                editor.IsEnabled = !_start.ReadOnly && list.Count > 1;
                host.Content = editor;
                host.IsEnabled = true;
                Preview(selected);
                if (applying)
                {
                    var notice = state.BroadcastAccepted
                        ? T("Format saved. Windows notification requested.","格式已儲存，已要求 Windows 通知其他程式。")
                        : T("Format saved. Some apps may need to reopen.","格式已儲存。部分程式可能要重新開啟。");
                    Notify(title + "  ·  " + notice);
                    Sound(true);
                }
                if (restoreFocus) editor.Children[0].Focus();
            }
            catch (Exception)
            {
                if (ticket!=sequence || !panel.IsLoaded) return;
                message.Text = applying
                    ? T("Could not confirm the format. Refresh to read the current value.","確認唔到格式，請重新整理讀取目前數值。")
                    : T("Windows did not provide the available formats.","Windows 未能提供格式。");
                AutomationProperties.SetName(message,message.Text);
                sample.Text = "";
                var retry = Button(T("Read again","重新讀取"),async ()=>await LoadData(),"Ghost",key+".Read");
                host.Content = retry;
                host.IsEnabled = true;
                if (restoreFocus) retry.Focus();
            }
            finally { if (applying) writing = false; }
        }
        panel.Loaded += async (_,_)=>await LoadData();
        _refresh.Add(()=>LoadData());
        return Card(panel);
    }
}
