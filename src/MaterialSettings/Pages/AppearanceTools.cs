using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private FrameworkElement AccentEditor()
    {
        var name=T("Accent color","強調色");
        var patch = new Border { Width=46,Height=46,CornerRadius=new CornerRadius(23),
            Background=new SolidColorBrush((Color)ColorConverter.ConvertFromString(_prefs.Accent)) };
        var code=new TextBox { Text=_prefs.Accent,MaxLength=7,FontFamily=new FontFamily("Consolas") }.Named(name+" HEX");
        var body = Stack(Text(name,15,"Ink",true),
            Sub(T("Type a hex color or adjust red, green and blue. Text contrast adapts to the theme.",
                "輸入十六進制色碼，或者調校紅、綠、藍。文字對比會跟主題調整。")).Space(0,4,0,12));
        body.Children.Add(Columns(patch.Space(0,0,14),code,false));
        var color=((SolidColorBrush)patch.Background).Color;
        var bars = new List<Slider>();
        bool updating = false;
        foreach (var (key,initial) in new[] {("R",color.R),("G",color.G),("B",color.B)})
        {
            var range = new Slider { Minimum=0,Maximum=255,Value=initial,TickFrequency=1,IsSnapToTickEnabled=true,MinHeight=35 }.Named(name+" "+key);
            bars.Add(range);
            body.Children.Add(Columns(Text(key,14,"Secondary").Space(0,0,14),range,false));
            range.ValueChanged += (_,_) =>
            {
                if(updating)return;
                updating = true;
                color=Color.FromRgb((byte)bars[0].Value,(byte)bars[1].Value,(byte)bars[2].Value);
                patch.Background=new SolidColorBrush(color);
                code.Text=color.ToString().Remove(1,2);
                updating = false;
            };
        }
        bool Valid() => System.Text.RegularExpressions.Regex.IsMatch(code.Text,"^#[0-9a-fA-F]{6}$");
        code.TextChanged+=(_,_)=>{
            if(updating || !Valid())return;
            updating = true;
            color=(Color)ColorConverter.ConvertFromString(code.Text);
            patch.Background=new SolidColorBrush(color);
            bars[0].Value=color.R;bars[1].Value=color.G;bars[2].Value=color.B;
            updating=false;
        };
        var actions=new WrapPanel();
        actions.Children.Add(Button(T("Apply color","套用顏色"),()=>
        {
            if (!Valid()) { Notify(T("Enter a six-digit color such as #176746.","請輸入六位色碼，例如 #176746。"));return; }
            _prefs.Accent=code.Text.ToUpperInvariant();Consumed(true);
        },"Primary").Space(0,0,8,4));
        actions.Children.Add(Button(T("Reset","重設"),()=>{_prefs.Accent="#176746";Consumed(true);},"Ghost"));
        body.Children.Add(actions);return Card(body);
    }

    private void MotionEditor()
    {
        OpenLayer("motion",540);
        SheetContent.Children.Add(SheetHeader(T("Animation editor","動畫編輯器")));
        string[] english=["Page entry","List rows","Cards","Dialogs","Menus","Sheets","Tooltips","Toasts","Switches","Charts","Progress","Live values","Tabs","Hover","Button shine"];
        string[] chinese=["頁面進場","清單項目","卡片","對話框","選單","面板","工具提示","通知","開關","圖表","進度","即時數值","分頁","指標停留","按鈕光澤"];
        var label=T("Element","元素");
        var pick=Combo(label,english.Select((x,i)=>T(x,chinese[i])).ToArray(),0);
        SheetContent.Children.Add(pick.Space(0,0,0,10));
        var form=new StackPanel();
        SheetContent.Children.Add(form);
        void Options()
        {
            form.Children.Clear();
            string type=AnimationOption.Kinds[pick.SelectedIndex];
            var value=_prefs.Animations.GetValueOrDefault(type)??new AnimationOption();
            var preview=Card(Text(T("Preview","預覽"),18,"OnTint",true),18,"Tint");
            form.Children.Add(preview);
            if (!Motion) form.Children.Add(Sub(T("Motion is off. Check app and Windows accessibility preferences.","動畫已經關閉。請檢查程式同 Windows 協助工具設定。")));
            void Update(AnimationOption changed)
            {
                value=changed.Bounded();_prefs.Animations[type]=value;Save();
                Animate(preview,type);
            }
            form.Children.Add(PreferenceToggle(T("Enabled","啟用"),T("Use this transition.","使用呢個過場效果。"),value.Enabled,b=>Update(value with{Enabled=b})));
            void AddSlider(string name,int min,int max,int current,Action<int> changed)
            {
                var count=Text(current.ToString(),14,"Accent");
                var input=new Slider { Minimum=min,Maximum=max,Value=current,IsSnapToTickEnabled=true,TickFrequency=1,MinHeight=38 }.Named(name);
                input.ValueChanged+=(_,_)=>count.Text=$"{input.Value:0}";
                input.PreviewMouseLeftButtonUp+=(_,_)=>changed((int)input.Value);
                input.KeyUp+=(_,_)=>changed((int)input.Value);
                form.Children.Add(Columns(Text(name),count));form.Children.Add(input);
            }
            AddSlider(T("Global speed (%)","整體速度 (%)"),30,250,_prefs.MotionSpeed,x=>{_prefs.MotionSpeed=x; Update(value);});
            AddSlider(T("Duration (ms)","持續時間（毫秒）"),30,2000,value.Duration,x=>Update(value with{Duration=x}));
            AddSlider(T("Start delay (ms)","延遲（毫秒）"),0,1000,value.Delay,x=>Update(value with{Delay=x}));
            AddSlider(T("Distance (DIP)","距離（DIP）"),0,64,value.Distance,x=>Update(value with{Distance=x}));
            string[] easing=["Standard","Linear","Emphasized","Spring"];
            form.Children.Add(Text(T("Easing","緩動方式"),14,"Secondary").Space(0,4,0,6));
            form.Children.Add(Combo(T("Easing","緩動方式"),[T("Standard","標準"),T("Linear","線性"),T("Emphasized","強調"),T("Spring","彈簧")],
                Array.IndexOf(easing,value.Easing),i=>Update(value with{Easing=easing[i]})));
            var actions=new WrapPanel().Space(0,12);
            actions.Children.Add(Button(T("Preview","預覽"),()=>Animate(preview,type),"Primary").Space(0,0,8,4));
            actions.Children.Add(Button(T("Reset selected","重設所選"),()=>{_prefs.Animations.Remove(type);Save();Options();}).Space(0,0,8,4));
            actions.Children.Add(Button(T("Reset all","全部重設"),()=>{_prefs.Animations.Clear();_prefs.MotionSpeed=100;Save();Options();},"Ghost"));
            form.Children.Add(actions);
        }
        pick.SelectionChanged+=(_,_)=>Options();
        Options();FirstInSheet();
    }
}
