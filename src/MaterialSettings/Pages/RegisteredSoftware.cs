using System.Runtime.InteropServices;
using System.Text;
using MaterialSettings.Platform;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private void SoftwareInventory(bool updates)
    {
        string header = updates ? T("Local update history","本機更新記錄") : T("Packaged apps","封裝應用程式");
        if (Private)
        {
            Add(Card(Stack(Text(header,16,"Ink",true),Sub(T("Details are hidden for this session.","今次工作階段會隱藏詳細資料。")))));
            return;
        }
        var title=Text(header,17,"Ink",true);
        var status=Sub(T("Reading local records…","讀取緊本機記錄…"));
        var area=Stack(title,status);
        Add(Card(area));
        area.Loaded += async (_,_) =>
        {
            if (area.Tag!=null) return;
            area.Tag=true;
            try
            {
                if (updates)
                {
                    var history = await Task.Run(()=>InstalledInventory.Updates(500)).WaitAsync(TimeSpan.FromSeconds(12));
                    if (!area.IsLoaded) return;
                    var rows=history.Select(record =>
                    {
                        string kind = record.Operation switch { 1=>T("Installation","安裝"),2=>T("Removal","移除"),_=>T("Other","其他") };
                        string result = record.Result switch
                        {
                            "Not started"=>T("Not started","未開始"),"In progress"=>T("In progress","進行中"),
                            "Succeeded"=>T("Succeeded","成功"),"Succeeded with errors"=>T("Partially successful","部分成功"),
                            "Failed"=>T("Failed","失敗"),"Aborted"=>T("Canceled","已取消"),_=>T("Unknown","未知")
                        };
                        string date = record.Date.HasValue ? LocalTime.Format(record.Date.Value) : T("Date unavailable","未有日期");
                        return new SoftwareRow(record.Title,kind + "  ·  " + result + "  ·  " + date,null);
                    }).ToArray();
                    BrowseSoftware(area,rows,status,true);
                }
                else
                {
                    var programs=await Task.Run(InstalledInventory.Apps).WaitAsync(TimeSpan.FromSeconds(16));
                    if (!area.IsLoaded) return;
                    var rows=programs.Select(x=>new SoftwareRow(x.Name,
                        string.Join("  ·  ",new[]{x.Publisher,x.Version}.Where(p=>p.Length>0)),x)).ToArray();
                    BrowseSoftware(area,rows,status,false);
                }
            }
            catch(Exception)
            {
                status.Text=updates ? T("The local update log is unavailable. Review history in Windows Settings.",
                    "暫時無法讀取更新記錄，請喺 Windows 設定檢視。") : T("Windows could not list the registered packages. Try refreshing the page.",
                    "Windows 暫時列唔到已登記嘅套件。請重新整理。");
            }
        };
    }

    private sealed record SoftwareRow(string Name,string Detail,InstalledAppInfo? Package);

    private void BrowseSoftware(StackPanel content,SoftwareRow[] data,TextBlock status,bool history)
    {
        int limit=12;
        var entries=new StackPanel();
        IReadOnlyList<SoftwareRow> visible=data;
        void Display()
        {
            entries.Children.Clear();
            status.Text=history
                ? T($"{visible.Count} of {data.Length} local events. The most recent 500 records are available. No update scan was started.",
                    $"顯示 {visible.Count} 項，共 {data.Length} 個本機事件。最多讀取最近 500 項。冇啟動更新掃描。")
                : T($"{visible.Count} of {data.Length} packages registered for this user.",$"顯示 {visible.Count} 項，呢個使用者有 {data.Length} 個已登記套件。");
            foreach(var row in visible.Take(limit))
            {
                if (row.Package is not { } installed)
                    entries.Children.Add(Stack(Text(row.Name,14,"Ink",true),Sub(row.Detail)).Space(0,10,0,10));
                else
                {
                    var b=ActionRow("\uE7B8",row.Name,row.Detail,async ()=>
                    {
                        if (_start.ReadOnly) return;
                        bool sent=false;
                        try { sent=await Task.Run(()=>InstalledInventory.OpenAppSettings(installed)); }
                        catch(Exception) { }
                        Notify(sent ? T("Requested the package options in Windows Settings.","已要求喺 Windows 設定開啟套件選項。") :
                            T("Could not verify this package. Refresh and try again.","核對唔到呢個套件，請重新整理再試。"));
                    },"\uE8A7");
                    b.ToolTip=T("Review this app in Windows Settings","喺 Windows 設定檢查呢個程式");
                    entries.Children.Add(b);
                }
                entries.Children.Add(Separator());
            }
            if (visible.Count>limit)
                entries.Children.Add(Button(T("Show 12 more","再顯示 12 項"),()=>{limit+=12;Display();}).Space(0,10));
        }
        content.Children.Add(LocalFilter(history?T("Filter by update, date or result","按更新、日期或結果篩選"):
            T("Filter by name, publisher or version","按名稱、發行商或版本篩選"),match=>
        {
            var selected=data.Where(x=>match(x.Name+" "+x.Detail)).ToList();
            visible=selected;limit=12;Display();
        }).Space(0,16,0,8));
        content.Children.Add(entries);
        Display();
    }

    private void DefaultAssociations()
    {
        if (Private)
        {
            Add(Card(Text(T("Current associations are hidden for this session.","今次工作階段會隱藏目前嘅關聯程式。"))));
            return;
        }
        var answer=Sub(T("Enter a file extension, such as .pdf, or a web protocol.","請輸入副檔名，例如 .pdf，或者網頁通訊協定。"));
        var input = new TextBox { Text = ".pdf",MaxLength=36 }.Named(T("Extension or protocol","副檔名或通訊協定"));
        void Lookup()
        {
            string key=input.Text.Trim().ToLowerInvariant();
            if (!System.Text.RegularExpressions.Regex.IsMatch(key,@"\A(?:\.[a-z0-9]{1,24}|https?|mailto)\z"))
            {answer.Text=T("Use an extension, http, https or mailto.","請用副檔名、http、https 或者 mailto。");return;}
            const uint friendlyAppName = 4;
            uint length=1024;
            var text=new StringBuilder((int)length);
            int result=AssocQueryString(key[0]=='.'?0u:0x1000u,friendlyAppName,key,null,text,ref length);
            answer.Text=result==0 && text.Length>0?text.ToString():T("No default application was reported.","未有預設應用程式資料。");
        }
        input.KeyDown+=(_,e)=>{if(e.Key==Key.Enter){e.Handled=true;Lookup();}};
        var look=Button(T("Look up","查閱"),Lookup);
        var shortcuts=new WrapPanel();
        foreach (string item in new[]{".txt",".jpg",".mp4",".pdf","https","mailto"})
            shortcuts.Children.Add(Button(item,()=>{input.Text=item;Lookup();},"Ghost").Space(0,0,6,4));
        Add(Card(Stack(Text(T("Check a default app","檢查預設程式"),16,"Ink",true).Space(0,0,0,10),
            Columns(input,look.Space(8)),shortcuts,answer)));
    }

    [DllImport("shlwapi.dll",EntryPoint="AssocQueryStringW",CharSet=CharSet.Unicode,ExactSpelling=true)]
    private static extern int AssocQueryString(uint flags,uint type,string association,string? extra,StringBuilder output,ref uint length);
}
