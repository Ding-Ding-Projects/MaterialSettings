using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public static partial class SettingGuides
{
    private static void AddDevicesGuides(Dictionary<string, PageGuide> guides)
    {
        guides.Add("bluetooth", new(
            "Recognize a paired accessory",
            "認出已配對嘅配件",
            "Compare names in the Devices list and open the entry that matches your accessory.",
            "比較裝置清單嘅名稱，開返同配件相符嗰項。",
            "A paired device can appear while switched off or disconnected.",
            "配對咗但熄咗或者斷線嘅配件都可能顯示。"));
        guides.Add("bluetooth-devices", new(
            "Distinguish a paired device from an active one",
            "分清已配對同已連線裝置",
            "Read the status beside the accessory and compare it with the state on the accessory itself.",
            "睇配件旁邊嘅狀態，再同配件本身顯示對一對。",
            "Some accessories connect to another nearby computer or phone automatically.",
            "有啲配件會自動連去另一部附近電腦或手機。"));
        guides.Add("printers", new(
            "Confirm which printer Windows recognizes",
            "確認 Windows 識邊部印表機",
            "Select the printer entry and compare its name and available actions with the equipment you intend to use.",
            "揀印表機項目，對照名稱同可用動作係咪你想用嗰部。",
            "A model can appear more than once when set up through different connections.",
            "同一型號經唔同連線設定，可能會出現多次。"));
        guides.Add("printers-default", new(
            "Find where new print jobs will go",
            "查新列印工作預設去邊",
            "Inspect the default-printer setting and check whether Windows manages it automatically.",
            "睇預設印表機設定，留意係咪交畀 Windows 自動管理。",
            "A print dialog can override the default for a single job.",
            "列印對話框可以為一次工作另揀印表機。"));
        guides.Add("printers-queue", new(
            "Identify a stalled document",
            "搵卡住嘅列印文件",
            "Select the intended printer, open its queue and compare document names and statuses.",
            "揀目標印表機，開佇列比較文件名同狀態。",
            "A job in another printer's queue will not appear here.",
            "去咗另一部印表機嘅工作唔會喺呢度出現。"));
        guides.Add("mobile-devices", new(
            "Check how this PC is linked to a phone",
            "查電腦點樣連住手機",
            "Review visible linked devices and compare the account context before choosing any device action.",
            "先睇已連結裝置同帳戶背景，再揀要唔要操作某部裝置。",
            "Phone integration varies by platform, device and Windows release.",
            "手機整合視乎平台、裝置同 Windows 版本。"));
        guides.Add("camera", new(
            "Check whether Windows detects a webcam",
            "查 Windows 偵測到攝影機未",
            "Select the camera by name and inspect the preview or image controls offered by its driver.",
            "按名稱揀攝影機，再睇驅動提供嘅預覽或者畫面控制。",
            "If no image appears, check the camera's physical shutter before assuming a settings cause.",
            "冇畫面先睇攝影機實體遮蓋，唔好即刻當係設定出事。"));
        guides.Add("mousetouchpad", new(
            "Make the pointer easier to control",
            "令滑鼠指標好控制啲",
            "Try a small change to pointer speed and check it with ordinary movements on your desk.",
            "小幅調整指標速度，用平時枱面操作試吓。",
            "Mouse vendor tools can set additional sensitivity outside Windows.",
            "滑鼠廠商工具可能有獨立靈敏度設定。"));
        guides.Add("mouse-scrolling", new(
            "Stop the wrong window from scrolling",
            "避免捲動唔應該郁嘅視窗",
            "In Mouse, review the inactive-window setting and compare the wheel behavior over two overlapping windows.",
            "喺滑鼠睇非使用中視窗選項，再喺兩個疊住嘅視窗試滾輪。",
            "Individual applications can implement their own wheel behavior.",
            "有啲應用程式自己處理滾輪。"));
        guides.Add("devices-touchpad", new(
            "Reduce accidental taps while typing",
            "減少打字嗰陣誤碰觸控板",
            "Open Taps and inspect touchpad sensitivity before disabling a gesture you want to keep.",
            "開點按，先睇靈敏度，再決定有冇必要停用平時有用嘅手勢。",
            "Precision touchpads expose more choices than some vendor-specific devices.",
            "精確式觸控板通常比部分廠商專用裝置有更多選項。"));
        guides.Add("touchpad-gestures", new(
            "Find what a three-finger swipe does",
            "查三指滑動有咩用途",
            "Open the three-finger or four-finger section and read the current swipe and tap assignments.",
            "開三指或四指部分，睇目前滑動同點按分配咗咩動作。",
            "A device may offer tapping without supporting every swipe assignment.",
            "裝置可能支援點按，但唔支援所有滑動用途。"));
        guides.Add("devices-touch", new(
            "Find available touch gestures",
            "搵可用嘅觸控手勢",
            "Open the Touch page and check which edge or multi-finger controls your display offers.",
            "開觸控頁，睇螢幕提供邊啲邊緣或多指控制。",
            "The page may be absent on a PC without touch hardware.",
            "冇觸控硬件嘅電腦可能冇呢頁。"));
        guides.Add("pen", new(
            "Check how stylus input is configured",
            "查手寫筆點樣設定",
            "Review the writing-hand and related pen controls shown for your device.",
            "睇裝置提供嘅慣用手同其他手寫筆控制。",
            "A pen that writes without Bluetooth may still need pairing for its shortcut button.",
            "支援免藍牙書寫嘅筆，捷徑掣仍然可能要配對先用到。"));
        guides.Add("pen-button", new(
            "Identify a stylus button shortcut",
            "查手寫筆按鈕捷徑",
            "Compare the listed actions for click, double-click or press-and-hold if your pen shows those choices.",
            "有相應選項嘅話，比較單按、連按兩下同長按各自做咩。",
            "Buttons and supported gestures differ by pen model.",
            "唔同手寫筆型號有唔同按鈕同支援手勢。"));
        guides.Add("autoplay", new(
            "Review prompts for removable media",
            "睇可移除媒體插入時嘅提示",
            "Compare the rows for removable drives and memory cards before choosing how each should be handled.",
            "先比較卸除式磁碟同記憶卡兩行，再揀點處理。",
            "Different media can have separate defaults on the same PC.",
            "同一部電腦唔同媒體可以有各自嘅預設值。"));
        guides.Add("usb", new(
            "Read why a USB connection is being reported",
            "了解 USB 連線提示關乜事",
            "Check the USB notification options and match any device notice to the port or cable currently in use.",
            "睇 USB 通知選項，再將提示對返而家用緊嘅連接埠或線材。",
            "Port and cable capability determine which USB-C modes can operate.",
            "USB-C 支援咩模式要睇連接埠同線材。"));
        guides.Add("wheel", new(
            "Review the choices available on Surface Dial",
            "睇 Surface Dial 可用嘅選擇",
            "Compare the tools listed for a paired dial and any application-specific assignments shown.",
            "睇已配對轉盤列出嘅工具，同埋有冇個別應用程式分配。",
            "Without a paired compatible dial, the entry may not appear.",
            "冇配對相容嘅轉盤可能睇唔到呢項。"));
    }
}
