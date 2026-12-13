using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private void StartWizard()
    {
        CloseLayer(false);
        _setup = true; _prefs.SetupComplete = false;
        _prefs.WizardStep = 0; Save(); LayoutShell(true);
        BodyScroll.ScrollToHome();
    }

    private void EndWizard()
    {
        _prefs.SetupComplete = true;
        _prefs.WizardStep = 0;
        if (!Save()) { _prefs.SetupComplete = false; return; }
        _setup = false;
        _page = DirectoryIndex.Resolve(_start.Page ?? _prefs.StartPage).Id;
        _history.Visit(_page);
        LayoutShell(true); BodyScroll.ScrollToHome();
        Sound(true);
    }

    private void BuildSetup()
    {
        int step = _prefs.WizardStep;
        var title = new[] { T("Welcome to Material Settings","歡迎使用 Material Settings"),
            T("Choose your look","揀你鍾意嘅外觀"), T("Make Home yours","設定你嘅首頁") }[step];
        var sub = new[] { T("Choose a language for this app. Your Windows language stays the same.","揀呢個程式用嘅語言。Windows 嘅語言唔會改。"),
            T("Preview your theme and adjust the reading size.","即時預覽主題，調校文字大小。"),
            T("Choose shortcuts to pin. You can change them later on Home.","揀要釘選嘅捷徑，之後可以喺首頁更改。") }[step];
        var wrap = new StackPanel { MaxWidth = 660, VerticalAlignment = VerticalAlignment.Center };
        wrap.Margin = new Thickness(0,_narrow ? 4 : 28,0,0);
        var panel = new StackPanel();
        if (!_narrow)
        {
            var art = new Image { Source=(ImageSource)FindResource("DeviceArt"), Width=145, Height=100,
                HorizontalAlignment=HorizontalAlignment.Left }.Space(0,0,0,16);
            panel.Children.Add(art);
        }
        panel.Children.Add(Text(T($"Step {step + 1} of 3",$"第 {step+1} 步，共 3 步"),13,"Accent",true));
        panel.Children.Add(Meter(step+1,3).Space(0,9,0,19));
        panel.Children.Add(Text(title,_narrow?24:30,"Ink",true).Named(title,"WizardTitle"));
        panel.Children.Add(Sub(sub).Space(0,8,0,18));
        if (step == 0)
        {
            foreach (var language in Enum.GetValues<Language>())
            {
                bool selected = _prefs.Language == language;
                string label = LanguageName(language);
                var choice = ActionRow("\uE775",label,"",()=>{_prefs.Language=language; Consumed();},
                    selected ? "\uE73E" : "");
                if (selected) choice.Paint(Control.BackgroundProperty,"Tint");
                choice.Named(label,"Language." + language);
                AutomationProperties.SetItemStatus(choice,selected?T("Selected","已選擇"):"");
                panel.Children.Add(choice.Space(0,0,0,5));
            }
        }
        else if (step == 1)
        {
            panel.Children.Add(AppearancePreview());
            panel.Children.Add(TextScalePreview());
            panel.Children.Add(PreferenceToggle(T("Use motion","使用動畫"),T("Follow Windows reduced-motion settings.","跟隨 Windows 減少動態效果嘅設定。"),_prefs.Motion,v=>_prefs.Motion=v));
        }
        else
        {
            foreach (var id in new[]{"display","sound","network-wifi","bluetooth","appsfeatures","windowsupdate","mousetouchpad","storagesense"})
            {
                var page = DirectoryIndex.Resolve(id);
                var label = page.Name(_language);
                var sw = Switch(label,_prefs.Pins.Contains(id), v=> { if(v)_prefs.Pins.Add(id);else _prefs.Pins.Remove(id);Save(); });
                panel.Children.Add(Columns(Columns(Icon(page.Glyph).Space(0,0,12),Text(label,15),false),sw));
            }
        }
        var actions = new WrapPanel().Space(0,20);
        if (step > 0) actions.Children.Add(Button(T("Back","上一步"),()=>{_prefs.WizardStep--; Save(); Render(false); BodyScroll.ScrollToHome();},"Ghost","WizardBack").Space(0,0,6,5));
        actions.Children.Add(Button(T("Skip setup","略過設定"),EndWizard,"Ghost","Skip").Space(0,0,6,5));
        actions.Children.Add(Button(step==2?T("Open Home","開啟首頁"):T("Next","下一步"),()=>
        {
            if (step == 2) EndWizard();
            else { _prefs.WizardStep++; Save(); Render(false); BodyScroll.ScrollToHome(); }
        },"Primary","Next"));
        panel.Children.Add(actions);
        wrap.Children.Add(Card(panel,_narrow ? 16 : 32,"Surface",26));
        wrap.Children.Add(Text(VersionLabel,12,"Secondary").Space(5));
        Add(wrap);
    }
}
