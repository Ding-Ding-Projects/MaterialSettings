using Microsoft.Win32;
using System.Media;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private static string LanguageName(Language mode) => mode switch
    {
        Core.Language.Cantonese=>"廣東話（香港）", Core.Language.Bilingual=>"English + 廣東話", _=>"English"
    };
    private string AppearanceName(Appearance mode) => mode switch
    {
        Appearance.Light=>T("Light","淺色"),Appearance.Dark=>T("Dark","深色"),_=>T("System","跟隨系統")
    };

    private FrameworkElement Preference(string title, string description, FrameworkElement action, bool compact = false)
    {
        var labels = Stack(Text(title,15,"Ink",true),Sub(description));
        labels.VerticalAlignment = VerticalAlignment.Center;
        var panel = Pair(labels,action,_narrow && !compact);
        return panel.Space(17,12,17,12);
    }

    private FrameworkElement PreferenceToggle(string title, string description, bool value, Action<bool> setter,bool reload=false)
    {
        var sw=Switch(title,value,x=>{setter(x); if(reload)Consumed();else Save();});
        return Preference(title,description,sw,true);
    }

    private FrameworkElement TextScalePreview()
    {
        var label = T("App text size","程式文字大小");
        var preview = Text(T("Make the whole workspace easier to read.","調大成個工作區，睇得更清楚。"),14,"Secondary");
        var readout=Text(_prefs.TextPercent+"%",14,"Accent",true);
        var slider = new Slider { Minimum=85,Maximum=150,SmallChange=5,LargeChange=10,TickFrequency=5,
            IsSnapToTickEnabled=true,Value=_prefs.TextPercent,MinHeight=40,VerticalAlignment=VerticalAlignment.Center }.Named(label,"TextScale");
        slider.ValueChanged+=(_,_)=>{readout.Text=$"{slider.Value:0}%";preview.FontSize=14*slider.Value/_prefs.TextPercent;};
        var apply=Button(T("Apply","套用"),()=>{_prefs.TextPercent=(int)slider.Value; Consumed();},null,"ApplyTextSize");
        return Card(Stack(Columns(Text(label,15,"Ink",true),readout),preview.Space(0,7,0,4),Columns(slider,apply.Space(12))),17);
    }

    private FrameworkElement ToneSlider(bool english)
    {
        var title=english?T("English tone","英文語氣"):T("Cantonese tone","廣東話語氣");
        var slider = new Slider { Minimum=1, Maximum=5, TickFrequency=1, IsSnapToTickEnabled=true,
            Value=english?_prefs.EnglishTone:_prefs.CantoneseTone,MinHeight=42 }.Named(title);
        var preview=Sub("");
        void Sample()
        {
            string[] examples = english ? ["Settings saved.","All saved.","Saved and ready.","Saved. That was quick!","Saved. The settings have settled in."] :
                ["已儲存設定。","儲存好喇。","儲存好，可以繼續。","搞掂，快過閃電！","搞掂晒，啲設定坐定定等你。"];
            preview.Text = ((int)slider.Value).ToString() + "   " + examples[(int)slider.Value-1];
        }
        slider.ValueChanged+=(_,_)=>{ if(english)_prefs.EnglishTone=(int)slider.Value;else _prefs.CantoneseTone=(int)slider.Value; Sample();Save(); };
        Sample();
        return Stack(Text(title,15,"Ink",true),slider,preview).Space(18,14,18,14);
    }

    private void BuildPreferences()
    {
        Heading(T("Preferences","程式偏好"),T("These choices affect Material Settings only.","呢度嘅選項只會影響 Material Settings。"));
        var content = new List<(string Key,FrameworkElement Element)>();
        void Block(string label,string aliases,FrameworkElement element)
        {
            var panel=Stack(SectionLabel(label),element);
            content.Add((label + " " + aliases,panel));
        }
        Add(LocalFilter(T("Search preferences","搜尋程式偏好"),predicate=>
        {
            foreach (var item in content) item.Element.Visibility = predicate(item.Key)?Visibility.Visible:Visibility.Collapsed;
        }));
        var language=Combo(T("Language","語言"), Enum.GetValues<Language>().Select(LanguageName).ToArray(), (int)_prefs.Language, i=>{_prefs.Language=(Language)i;Consumed();});
        var appName=new TextBox { Text=_prefs.AppName, MaxLength=40, MinWidth=150 }.Named(T("App name","程式名稱"));
        appName.MaxWidth=220;
        var rename=Button(T("Save","儲存"),()=>{_prefs.AppName=appName.Text.Trim();Consumed();});
        Block(T("Language & identity","語言同名稱"),"English 廣東話 雙語 bilingual name title tone 語氣 emoji",Group([
            Preference(T("Language","語言"),T("Default: English. Bilingual mode shows both languages.","預設用英文。雙語模式會顯示兩種語言。"),language),
            Preference(T("App name","程式名稱"),T("Change the window title. Default: Material Settings.","更改視窗標題。預設係 Material Settings。"),Columns(appName,rename.Space(7))),
            ToneSlider(true),ToneSlider(false),
            PreferenceToggle(T("Show emoji in dialogs","對話框顯示表情符號"),T("Decorate confirmation headings. On by default.","喺確認標題旁邊加圖示。預設開啟。"),_prefs.Emojis,v=>_prefs.Emojis=v)
        ]));
        Block(T("Appearance","外觀"),"theme accent color colour light dark system scale size text 主題 顏色 縮放 大小",
            Stack(AppearancePreview(),AccentEditor(),TextScalePreview(),Group([
                PreferenceToggle(T("Compact rows","精簡行距"),T("Reduce spacing in desktop lists. Off by default.","縮細桌面清單行距。預設關閉。"),_prefs.Compact,v=>_prefs.Compact=v,true),
                PreferenceToggle(T("Motion","動畫"),T("Use transitions when Windows allows animations.","Windows 容許動畫時顯示過場效果。"),_prefs.Motion,v=>_prefs.Motion=v,true),
                PreferenceToggle(T("Low stimulation","低刺激模式"),T("Pause animations, reminders and cues.","暫停動畫、提示同音效。"),_prefs.LowStimulation,v=>_prefs.LowStimulation=v,true),
                ActionRow("\uE768",T("Animation editor","動畫編輯器"),T("Preview and adjust timing.","預覽同調校時間。"),MotionEditor)
            ])));
        Block(T("Notifications & sound","通知同音效"),"reminder sound mute quiet hours 提示 靜音 時段",Group([
            PreferenceToggle(T("Action sounds","操作音效"),T("Play brief cues after changes. Your system volume stays the same.","更改之後播短提示音，唔會更改系統音量。"),_prefs.Sounds,v=>{_prefs.Sounds=v;if(v)Sound(true);}),
            PreferenceToggle(T("Quiet hours","安靜時段"),T("Silence cues and reminders in the selected hours, Eastern time.","喺指定嘅北美東岸時段暫停提示音同提醒。"),_prefs.QuietEnabled,v=>_prefs.QuietEnabled=v),
            HoursChoice(true),HoursChoice(false),
            PreferenceToggle(T("Tidying reminder","整理提醒"),T("Show a small reminder at most once every three hours.","最多每三個鐘顯示一次整理提示。"),_prefs.Reminders,v=>_prefs.Reminders=v)
        ]));
        Block(T("Privacy & local data","私隱同本機資料"),"privacy personal wording vocabulary load replace clear import JSON school recent history data 個人 詞語 載入 歷史 記錄",
            Group([
                PreferenceToggle(T("Privacy mode","私隱模式"),T("Hide personal details, installed software and wallpaper previews.","隱藏個人資料、已安裝程式同桌布預覽。"),_prefs.Privacy,v=>_prefs.Privacy=v,true),
                PreferenceToggle(T("School mode","校園模式"),T("Use original wording and hide personal details. Clears recent destinations.","使用原文同隱藏個人資料，並清除最近瀏覽嘅設定。"),_prefs.School,v=>_prefs.School=v,true),
                PreferenceToggle(T("Remember recent pages","記住最近嘅頁面"),T("Keep up to 12 pages on this PC. Turn off to clear this list.","喺呢部電腦保留最多 12 頁。關閉會清除清單。"),_prefs.RememberHistory,v=>_prefs.RememberHistory=v),
                Preference(T("Personal wording","個人詞語"),_prefs.School?T("Paused in school mode.","校園模式已經暫停套用。"):
                    _wording.Loaded?T("Loaded on this PC. Drop another JSON file to replace it.","已喺本機載入。拖入另一個 JSON 檔案就可以取代。"):
                    T("No file loaded. Drop a JSON file anywhere in this window.","未有檔案。將 JSON 檔案拖入視窗就可以載入。"),
                    WordingButtons())
            ]));
        Block(T("Navigation & recovery","導覽同還原"),"start home tabs pins reset setup wizard tour 首頁 釘選 重設",
            Group([
                Preference(T("Start page","起始頁面"),T("Choose the section to open on launch.","揀啟動時開啟嘅分類。"),Combo(T("Start page","起始頁面"),
                    DirectoryIndex.Sections.Select(x=>x.Name(_language)).ToList(),Math.Max(0,DirectoryIndex.Sections.ToList().FindIndex(x=>x.Id==_prefs.StartPage)),
                    i=>{_prefs.StartPage=DirectoryIndex.Sections[i].Id; Save();})),
                ActionRow("\uE718",T("Manage pins","管理釘選"),T("Choose the shortcuts shown on Home.","揀首頁顯示嘅捷徑。"),PickPins),
                ActionRow("\uE8A9",T("Run setup again","重新設定"),T("Review language, appearance and pinned pages.","檢查語言、外觀同釘選頁面。"),StartWizard),
                ActionRow("\uE777",T("Reset app preferences","重設程式偏好"),T("Restore defaults without changing Windows settings.","還原預設值，唔會更改 Windows 設定。"),ConfirmReset)
            ]));
        foreach (var block in content) Add(block.Element);
        Add(Text(VersionLabel,12,"Secondary"));
    }

    private FrameworkElement HoursChoice(bool start)
    {
        var name=start?T("Start","開始"):T("End","結束");
        return Preference(name,T("Eastern time","北美東岸時間"),Combo(name,Enumerable.Range(0,24).Select(h=>$"{h:00}:00").ToArray(),
            start?_prefs.QuietStart:_prefs.QuietEnd,i=>{if(start)_prefs.QuietStart=i;else _prefs.QuietEnd=i;Save();}));
    }

    private void Ask(string title,string message,string confirmation,Action accepted)
    {
        OpenLayer("confirm",490);
        SheetContent.Children.Add(SheetHeader((_prefs.Emojis?"💬  ":"")+title));
        SheetContent.Children.Add(Text(message,15,"Secondary").Space(9,6,9,20));
        var actions=new WrapPanel();
        actions.Children.Add(Button(T("Cancel","取消"),()=>CloseLayer(),"Ghost","Cancel").Space(0,0,10,6));
        actions.Children.Add(Button(confirmation,()=>{CloseLayer();accepted();},null,"Confirm"));
        SheetContent.Children.Add(actions);
        FirstInSheet();
    }

    private void ConfirmReset() => Ask(T("Reset preferences?","重設偏好？"),
        T("This will remove your shortcuts, app preferences, saved history and personal wording from this app.",
          "呢個操作會移除程式捷徑、偏好、瀏覽記錄同個人詞語。"),T("Reset","重設"),()=>
    {
        if (!_wording.Clear()) { Notify(T("Could not clear saved wording.","清除唔到已儲存詞語。"));return; }
        var defaults=new Preferences { SetupComplete=true };
        foreach(var property in typeof(Preferences).GetProperties().Where(x=>x.CanWrite))
            property.SetValue(_prefs,property.GetValue(defaults));
        Consumed(true);
    });

    private FrameworkElement WordingButtons()
    {
        var buttons=new WrapPanel();
        buttons.Children.Add(Button(_wording.Loaded?T("Replace","取代"):T("Load JSON","載入 JSON"),PickWording,null,"LoadWording").Space(0,0,6,4));
        if (_wording.Loaded) buttons.Children.Add(Button(T("Clear","清除"),()=>
        {
            if (_wording.Clear()) { LayoutShell(true); Notify(T("Original wording restored.","已經還原原文。")); }
            else Notify(T("Could not remove the local copy.","未能移除本機副本。"));
        },"Ghost","ClearWording"));
        return buttons;
    }

    private void PickWording()
    {
        var picker=new OpenFileDialog { Title=T("Choose personal wording","揀個人詞語檔案"),Filter="JSON (*.json)|*.json",Multiselect=false };
        if(picker.ShowDialog(this)==true)ImportWording(picker.FileName);
    }

    private static string[]? Dropped(DragEventArgs e) => e.Data.GetDataPresent(DataFormats.FileDrop)
        ? e.Data.GetData(DataFormats.FileDrop) as string[] : null;
    private void OnDragOver(object sender, DragEventArgs e)
    {
        if(Dropped(e) is not { } files || files.Length==1 && !files[0].EndsWith(".json",StringComparison.OrdinalIgnoreCase) && _page=="personalization-background")return;
        e.Effects=DragDropEffects.Copy;e.Handled=true;
    }
    private void OnDrop(object sender, DragEventArgs e)
    {
        if (Dropped(e) is not { } files) return;
        if (files.Length==1 && !files[0].EndsWith(".json",StringComparison.OrdinalIgnoreCase) && _page=="personalization-background")return;
        e.Handled=true;
        ImportWording(files.Length==1?files[0]:"");
    }

    private void ImportWording(string path)
    {
        if(!_wording.Import(path))
        {
            Notify(T("Choose one valid JSON wording file up to 256 KiB. Your previous wording is unchanged.",
                "請揀一個有效嘅 JSON 詞語檔，最多 256 KiB。原有詞語保持不變。"));
            Sound(false);return;
        }
        LayoutShell(true);
        if(_prefs.School) { Notify(T("Saved locally. School mode keeps the original wording.","已儲存喺本機。校園模式繼續使用原文。"));return; }
        Sound(true);
        CelebrationLabel.Text=_wording.Headline??T("Personal wording applied","已套用個人詞語");
        Celebration.Visibility=Visibility.Visible;
        Animate(CelebrationLabel,"Dialog");
        _celebration.Stop();_celebration.Start();
    }

    private long _lastSound;
    private void Sound(bool success)
    {
        if (_start.ReadOnly || !_prefs.Sounds || _prefs.LowStimulation || _prefs.IsQuiet(LocalTime.Now.Hour)) return;
        var now = Environment.TickCount64;
        if (now-_lastSound < 350) return;
        _lastSound = now;
        _ = Task.Run(() =>
        {
            try
            {
                var file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"Media","tada.wav");
                if (success && File.Exists(file)) { using var player = new SoundPlayer(file); player.PlaySync(); }
                else (success?SystemSounds.Asterisk:SystemSounds.Exclamation).Play();
            }
            catch (Exception) { /* An unavailable playback device cannot invalidate an operation. */ }
        });
    }
}
