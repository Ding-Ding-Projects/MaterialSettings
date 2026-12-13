using MaterialSettings.Devices;

namespace MaterialSettings.Core;

// The label describes a page's best available workflow, not current device
// support. Availability is resolved by the individual controls when opened.
public enum WorkflowKind { Edit, Inspect, Windows }

public static class SettingWorkflows
{
    public static WorkflowKind For(string id)
    {
        if (DeviceControls.ForPage(id).Any()) return WorkflowKind.Edit;
        if (PermissionModel.CapabilityFor(id) != null) return WorkflowKind.Inspect;
        return id switch
        {
            "display" or "bluetooth" or "network-wifi" or "printers" or "printers-default" or
            "sound-devices" or "apps-volume" or "personalization-background" or
            "background-slideshow" or "colors" or "colors-accent" or "regionformatting" => WorkflowKind.Edit,

            "about" or "nightlight" or "display-advanced" or "display-hdr" or "display-scale" or
            "display-multiple" or "project" or "remotedesktop" or "recovery" or "troubleshoot" or
            "sound-defaultinputproperties" or "sound-defaultoutputproperties" or "batterysaver-usagedetails" or
            "storagesense" or "disksandvolumes" or "savelocations" or
            "bluetooth-devices" or "printers-queue" or "usb" or "camera" or "mobile-devices" or
            "devices-touch" or "pen" or "pen-button" or "network-status" or "wifi-properties" or
            "network-ethernet" or "ethernet-addresses" or "network-dialup" or "network-cellular" or
            "network-hardware-properties" or "network-airplanemode" or "network-advancedsettings" or
            "network-data-usage" or "themes" or "lockscreen" or "personalization-start" or
            "taskbar" or "taskbar-behaviors" or "personalization-textinput" or "personalization-touchkeyboard" or
            "fonts" or "appsfeatures" or "installed-app-options" or "installed-app-background" or
            "startupapps" or "defaultapps" or "defaultapps-file-types" or "defaultapps-link-types" or
            "yourinfo" or "dateandtime" or "date-time-zone" or "regionlanguage" or "language-options" or
            "keyboard-advanced" or "gaming-gamemode" or "gaming-gamedvr" or "easeofaccess-highcontrast" or
            "easeofaccess-colorfilter" or "privacy-voiceactivation" or "windowsupdate" or
            "windowsupdate-history" => WorkflowKind.Inspect,

            _ => WorkflowKind.Windows
        };
    }
}
