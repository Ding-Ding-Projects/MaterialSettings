using Microsoft.Win32;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private record InstalledItem(string Name,string Description,long Size);

    private static List<InstalledItem> ReadPrograms(bool startup)
    {
        var results = new Dictionary<string,InstalledItem>(StringComparer.CurrentCultureIgnoreCase);
        foreach(var hive in new[] { RegistryHive.CurrentUser, RegistryHive.LocalMachine })
        foreach(var view in new[] { RegistryView.Registry64,RegistryView.Registry32 })
        {
            using var root = RegistryKey.OpenBaseKey(hive,view);
            using var index = root.OpenSubKey(startup ? @"Software\Microsoft\Windows\CurrentVersion\Run" :
                @"Software\Microsoft\Windows\CurrentVersion\Uninstall");
            if(index == null)continue;
            if(startup)
            {
                foreach(var name in index.GetValueNames().Where(x=>!string.IsNullOrWhiteSpace(x)))
                    results.TryAdd(name,new(name,hive==RegistryHive.CurrentUser?"user":"machine",0));
                continue;
            }
            foreach(var key in index.GetSubKeyNames())
            {
                try
                {
                    using var app=index.OpenSubKey(key);
                    if(app==null || app.GetValue("SystemComponent") is 1 || app.GetValue("DisplayName") is not string name || string.IsNullOrWhiteSpace(name)) continue;
                    var detail=string.Join("  ·  ",new[]{app.GetValue("Publisher") as string,app.GetValue("DisplayVersion") as string}
                        .Where(x=>!string.IsNullOrEmpty(x)));
                    var size=app.GetValue("EstimatedSize") is int k && k>0 ? 1024L*k : 0;
                    results.TryAdd(name,new(name,detail,size));
                }
                catch(Exception e) when (e is UnauthorizedAccessException or IOException or System.Security.SecurityException) { }
            }
        }
        return results.Values.OrderBy(x=>x.Name).ToList();
    }

    private void InstalledApps(bool startup)
    {
        if(Private)
        {
            Add(Card(Text(T("This list is hidden in privacy or read-only mode.","私隱或唯讀模式會隱藏呢個清單。"))));
            return;
        }
        var status=Sub(T("Reading registered desktop programs…","讀取緊已登記嘅桌面程式…"));
        var panel=Stack(status);
        Add(Card(panel));
        panel.Loaded+=async (_,_)=>{
            if (panel.Tag!=null)return;
            panel.Tag=true;
            try
            {
                var items=await Task.Run(()=>ReadPrograms(startup));
                if(!panel.IsLoaded)return;
                var list=new StackPanel();
                var sort=Combo(T("Sort","排序"),[T("Name A to Z","名稱升序"),T("Name Z to A","名稱降序"),T("Largest first","由大至細")],0);
                Predicate<string> filter=_=>true;
                int take=24;
                void Populate()
                {
                    list.Children.Clear();
                    var matches=items.Where(a=>filter(a.Name+" "+a.Description)).ToList();
                    status.Text=T($"{matches.Count} of {items.Count} desktop registrations. Windows may show additional packages.",
                        $"顯示 {matches.Count} 項，共 {items.Count} 個桌面程式登記。Windows 可能會有其他套件。");
                    if(sort.SelectedIndex==1)matches.Reverse();
                    else if(sort.SelectedIndex==2)matches=matches.OrderByDescending(a=>a.Size).ToList();
                    foreach(var row in matches.Take(take))
                    {
                        string desc=startup ? (row.Description=="user"?T("Current user","目前使用者"):T("All users","所有使用者")) :
                            string.Join("  ·  ",new[]{row.Description,row.Size>0?DeviceFacts.Size(row.Size):""}.Where(x=>x.Length>0));
                        list.Children.Add(Stack(Text(row.Name,15,"Ink",true),Sub(desc)).Space(0,10,0,10));
                        list.Children.Add(Separator());
                    }
                    if(take<matches.Count)list.Children.Add(Button(T("Show more","顯示更多"),()=>{take+=24;Populate();}));
                }
                var search=LocalFilter(T("Filter this list","篩選清單"),p=>{filter=p;take=24;Populate();});
                panel.Children.Insert(0,search); panel.Children.Insert(1,sort);
                sort.SelectionChanged+=(_,_)=>Populate();panel.Children.Add(list);Populate();
            }
            catch(Exception) { status.Text=T("This list could not be read. Open Windows Settings to review installed programs.",
                "讀取唔到清單。請開啟 Windows 設定檢查已安裝程式。"); }
        };
    }
}
