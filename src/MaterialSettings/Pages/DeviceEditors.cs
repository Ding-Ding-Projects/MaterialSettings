using MaterialSettings.Platform;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private FrameworkElement SettingRow(SystemSetting setting, bool shortForm = false)
    {
        var title = T(setting.Title,setting.Cantonese);
        var note = Sub(T(setting.Help,setting.HelpCantonese));
        if (shortForm) note.Visibility = Visibility.Collapsed;
        if (_prefs.Privacy && shortForm)
        {
            var page = DirectoryIndex.Resolve(setting.Page);
            return ActionRow(page.Glyph,title,T("Open the full settings page","開啟完整設定頁面"),()=>Navigate(page.Id));
        }
        var result = Sub(T("Reading…","讀取緊…"));
        AutomationProperties.SetLiveSetting(result, AutomationLiveSetting.Polite);
        var words = Stack(Text(title,15,"Ink",true),note,result);
        words.VerticalAlignment = VerticalAlignment.Center;
        var host = new ContentControl { HorizontalContentAlignment=HorizontalAlignment.Stretch, Focusable=false };
        bool timeout = setting.Id.StartsWith("sleep-timeout-",StringComparison.Ordinal) ||
            setting.Id.StartsWith("display-timeout-",StringComparison.Ordinal);
        bool slider = setting.Choices == null && !timeout && setting.Maximum - setting.Minimum > 1;
        var row = Pair(words,host, (_narrow && (timeout || slider || setting.Choices != null)) || shortForm && slider)
            .Space(18,shortForm ? 10 : 15,18,shortForm ? 10 : 15);
        int? last = null;
        bool busy = false;
        int seq = 0;
        string Format(int value)
        {
            if (setting.Choices != null) return T(setting.Choices[value], setting.ChoicesCantonese![value]);
            if (setting.Maximum == 1 && setting.Minimum == 0) return value == 1 ? T("On","開啟") : T("Off","關閉");
            if (timeout && value == 0) return T("Never","永不");
            if (setting.Id == "mouse-wheel-lines" && value == -1) return T("One screen","一個畫面");
            return setting.Unit switch
            {
                "%" => value + "%",
                "seconds" => T(value + " seconds",value + " 秒"),
                "lines" => T(value + " lines",value + " 行"),
                "characters" => T(value + " characters",value + " 字元"),
                _ => $"{value} {setting.Unit}".TrimEnd()
            };
        }

        async Task Change(int requested)
        {
            if (busy || last is not int expected || _start.ReadOnly || requested == expected) return;
            busy = true; host.IsEnabled = false; seq++;
            result.Text = T("Applying…","套用緊…");
            var reply = await _device.ApplyAsync(setting, expected, requested);
            busy = false;
            if (!row.IsLoaded) return;
            Show(reply);
            string message = reply.State switch
            {
                ChangeState.Confirmed => T("Setting updated","設定已更新"),
                ChangeState.Conflict => T("The setting changed elsewhere. Check the new value and try again.","其他地方改咗設定。請核對新數值再試。"),
                ChangeState.Different => T("Windows returned a different value.","Windows 回傳咗另一個數值。"),
                _ => T("Could not confirm the change. Refresh or open Windows Settings.","確認唔到變更。請重新整理或者開啟 Windows 設定。")
            };
            if (reply.State != ChangeState.Confirmed) { result.Text = message; result.Paint(TextBlock.ForegroundProperty,"Warning"); }
            Notify(title + " · " + message);
            if (reply.State == ChangeState.Confirmed) Sound(true);
        }

        async Task Read()
        {
            if (busy) return;
            int request = ++seq;
            var reading = await _device.ReadAsync(setting);
            if (request != seq || busy || !row.IsLoaded) return;
            Show(reading);
        }
        void Show(Reading reading)
        {
            last = reading.Value;
            host.IsEnabled = true;
            result.Paint(TextBlock.ForegroundProperty,"Secondary");
            if (last is not int value)
            {
                result.Text = T("Unavailable on this device","呢部裝置暫時用唔到");
                host.Content = IconButton("\uE72C",T("Read again","再讀取"), async () => await Read());
                return;
            }
            result.Text = Format(value);
            FrameworkElement editor;
            if (setting.Choices != null)
            {
                editor = Combo(title, setting.Choices.Select((c,i)=>T(c,setting.ChoicesCantonese![i])).ToList(),
                    value, async v=>await Change(v));
            }
            else if (timeout)
            {
                var input = new TextBox { Text = value.ToString(), MinWidth = 92, MaxLength = 10 }.Named(title);
                var submit = Button(T("Apply","套用"), async () =>
                {
                    if (int.TryParse(input.Text,out int seconds) && seconds >= 0)
                        await Change(seconds);
                    else result.Text = T("Enter whole seconds, 0 or more.","請輸入 0 或以上嘅整數秒。");
                });
                editor = Columns(input,submit.Space(8));
                if (!_narrow) editor.Width = 214;
            }
            else if (!slider) editor = Switch(title,value == 1,async on=>await Change(on?1:0));
            else
            {
                var line = new Slider { Minimum=setting.Minimum, Maximum=setting.Maximum, Value=value,
                    TickFrequency=setting.Step, IsSnapToTickEnabled=true, SmallChange=setting.Step, IsMoveToPointEnabled=true,
                    LargeChange=Math.Max(1,(setting.Maximum - setting.Minimum)/10), VerticalAlignment=VerticalAlignment.Center,
                    MinHeight=34 }.Named(title);
                if (!_narrow && !shortForm) line.Width=220;
                line.ValueChanged += (_,_) => result.Text = Format((int)line.Value);
                line.PreviewMouseLeftButtonUp += async (_,_)=>await Change((int)line.Value);
                line.PreviewKeyUp += async (_,e)=> { if (e.Key is Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End or Key.PageDown or Key.PageUp) await Change((int)line.Value); };
                line.TouchUp += async (_,_)=>await Change((int)line.Value);
                editor = line;
            }
            editor.Named(title, "Control." + setting.Id);
            AutomationProperties.SetHelpText(editor,T(setting.Help,setting.HelpCantonese));
            _focusTargets[setting.Id] = editor;
            editor.IsEnabled = !_start.ReadOnly;
            var focused = host.IsKeyboardFocusWithin;
            host.Content = editor;
            if (focused) editor.Focus();
        }
        _focusTargets[setting.Id] = host;
        row.Loaded += async (_,_)=>await Read();
        _refresh.Add(Read);
        return row;
    }

    private FrameworkElement RadioPanel(string kind) => Card(RadioRow(kind),0);

    private FrameworkElement RadioRow(string kind)
    {
        string label = kind == "Bluetooth" ? T("Bluetooth","藍牙") : "Wi-Fi";
        string id = kind == "Bluetooth" ? "bluetooth" : "network-wifi";
        if (_prefs.Privacy && _page == "home")
            return ActionRow(kind == "WiFi" ? "\uE701" : "\uE702",label,T("Manage connections","管理連線"),()=>Navigate(id));
        var summary = Sub(T("Reading…","讀取緊…"));
        var sw = Switch(label,false).Named(label,"Radio." + kind);
        sw.IsEnabled = false;
        var host = new StackPanel();
        var name = Button(label,()=>Navigate(id),"Ghost");
        name.Padding = new Thickness(0);
        name.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        name.Content = Stack(Text(label,15,"Ink",true),summary);
        var header = Columns(name,sw.Space(8));
        host.Children.Add(header);
        host.Margin = new Thickness(18,9,18,9);
        int version = 0;
        bool changing = false;
        async Task Refresh()
        {
            if (changing) return;
            int sequence = ++version;
            try
            {
                var radios = await DeviceRadios.ReadAsync().WaitAsync(TimeSpan.FromSeconds(5));
                if (sequence != version || !host.IsLoaded) return;
                var found = radios.Where(d=>d.Kind == kind).ToArray();
                if (found.Length != 1 || found[0].Enabled is not bool active)
                {
                    summary.Text = found.Length > 1 ? T("Multiple adapters. Choose one in Windows.","有多個介面卡。請喺 Windows 選擇。") :
                        T("No controllable radio found","搵唔到可控制嘅無線裝置");
                    sw.IsEnabled = false;
                    sw.Visibility = Visibility.Collapsed;
                    return;
                }
                sw.Visibility = Visibility.Visible;
                sw.IsChecked = active;
                sw.IsEnabled = !_start.ReadOnly;
                summary.Text = active ? T("On","開啟") : T("Off","關閉");
            }
            catch (Exception)
            {
                if (sequence != version) return;
                sw.IsEnabled = false; sw.Visibility = Visibility.Collapsed;
                summary.Text = T("Radio state unavailable","未能讀取無線裝置狀態");
            }
        }
        sw.Click += async (_,_) =>
        {
            bool on = sw.IsChecked == true;
            sw.IsChecked = !on;
            if (_start.ReadOnly || changing) return;
            if (!on)
            {
                string reason = kind == "WiFi" ? T("Wi-Fi connections will disconnect.","Wi-Fi 連線會中斷。") :
                    T("Bluetooth accessories, including keyboards or mice, will disconnect.","藍牙配件，包括鍵盤同滑鼠，都會斷線。");
                Ask(T("Turn off ","關閉 ") + label + "?",reason,T("Turn off","關閉"),async ()=>await Set(on));
            }
            else await Set(on);
        };
        async Task Set(bool enable)
        {
            if (changing || _start.ReadOnly) return;
            version++; changing=true; sw.IsEnabled=false;
            summary.Text = T("Waiting for Windows…","等緊 Windows 回應…");
            bool confirmed = false;
            try { confirmed = await DeviceRadios.SetAsync(kind,enable); }
            catch (Exception) { }
            finally { changing=false; }
            await Refresh();
            Notify(confirmed ? T("Radio state verified.","無線裝置狀態已確認。") :
                T("Change unconfirmed. Check permissions in Windows Settings.","未能確認更改。請喺 Windows 設定檢查權限。"));
        }
        host.Loaded += async (_,_)=>await Refresh();
        _refresh.Add(Refresh);
        return host;
    }
}
