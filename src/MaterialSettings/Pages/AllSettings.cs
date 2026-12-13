using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private void BuildAll()
    {
        Heading(DirectoryIndex.All.Name(_language),
            T("Find pages by what you can do here. Available actions depend on your devices, permissions and privacy settings.",
              "按程式可以做到嘅操作搵頁面。可用功能視乎裝置、權限同私隱設定。"));
        var kinds = new[]
        {
            T("Adjust here","喺程式調整"),
            T("Inspect or preview","查看資料或預覽"),
            T("Continue in Windows","去 Windows 繼續")
        };
        var all = DirectoryIndex.Routes.Values.Where(d=>!d.Section).ToArray();
        var matches = all;
        var summary = Text("",14,"Secondary").Space(2,0,0,12);
        AutomationProperties.SetAutomationId(summary,"AllSettingsCount");
        AutomationProperties.SetLiveSetting(summary,AutomationLiveSetting.Polite);
        var pages = new StackPanel();
        var byKind = Combo(T("Page type","頁面類別"),[T("All page types","所有頁面類別"),..kinds],0);
        byKind.MinHeight=48;
        AutomationProperties.SetAutomationId(byKind,"WorkflowFilter");

        void Show()
        {
            int kind = byKind.SelectedIndex-1;
            var filtered = matches.Where(d=>kind<0 || (int)SettingWorkflows.For(d.Id)==kind).ToArray();
            var sections = DirectoryIndex.Sections.Skip(1)
                .Select(c=>(category:c,rows:filtered.Where(p=>p.Category==c.Id).ToArray()))
                .Where(group=>group.rows.Length>0).ToArray();
            pages.Children.Clear();
            summary.Text = T($"{filtered.Length} of {all.Length} pages",$"顯示 {filtered.Length} 個頁面，共 {all.Length} 個");
            AutomationProperties.SetName(summary,summary.Text);
            if (filtered.Length==0)
                pages.Children.Add(Card(Text(T("No matching pages. Try another phrase or page type.","搵唔到頁面。試下其他字眼或者頁面類別。"))));
            foreach (var (section,items) in sections)
            {
                var name = section.Name(_language) + "  (" + items.Length + ")";
                var group = new Expander { Header=Text(name,16,"Ink",true), FontSize=16,
                    HorizontalContentAlignment=HorizontalAlignment.Stretch }.Paint(Control.ForegroundProperty,"Ink")
                    .Named(name,"AllSection."+section.Id);
                group.Expanded += (_,_) =>
                {
                    if (group.Content!=null) return;
                    var body = new StackPanel();
                    foreach (var item in items)
                    {
                        var parent = DirectoryIndex.Resolve(item.Parent);
                        var hint = kinds[(int)SettingWorkflows.For(item.Id)];
                        if (item.Parent!=section.Id) hint += "  ·  " + parent.Name(_language);
                        var title=item.Name(_language);
                        var row=ActionRow(item.Glyph,title,hint,()=>Navigate(item.Id)).Named(title,"AllPage."+item.Id);
                        AttachDestinationMenu(row,item);
                        body.Children.Add(row);
                    }
                    group.Content=body;
                };
                pages.Children.Add(Card(group,15));
                group.IsExpanded=filtered.Length<=12 || sections.Length==1;
            }
        }
        var filter=LocalFilter(T("Find a page or control","搵頁面或控制項"),predicate=>
        {
            // Evaluate a bounded search immediately. Avoid retaining an expired regex timer.
            matches=all.Where(d=>predicate(string.Join(" ",d.Title,d.Cantonese,d.Keywords,d.Id,
                string.Join(" ",DeviceControls.ForPage(d.Id).Select(c=>c.Title+" "+c.Cantonese))))).ToArray();
            Show();
        });
        byKind.SelectionChanged+=(_,_)=>Show();
        Add(Card(Stack(filter,Text(T("Page type","頁面類別"),13,"Secondary").Space(2,0,0,5),byKind)));
        Add(summary);
        Add(pages);
        Show();
    }
}
