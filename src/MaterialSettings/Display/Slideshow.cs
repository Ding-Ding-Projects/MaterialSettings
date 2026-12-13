using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using static MaterialSettings.Display.PanelView;

namespace MaterialSettings.Display;

internal static class Slideshow
{
    public static FrameworkElement Create(PanelView ui)
    {
        string title = ui.T("Picture album", "圖片相簿");
        if (SystemParameters.HighContrast) return ui.Section(title, Note(ui.T("Slideshow controls are unavailable in high contrast.",
            "使用高對比主題時唔可以控制投影片。")));
        if (ui.Private) return ui.Section(title, Note(ui.T("Privacy mode hides albums and disables changes.",
            "私隱模式會隱藏相簿，亦唔可以更改設定。")));
        var page = new StackPanel();
        var current = Note("");
        var folderName = Label("");
        var feedback = Note("");
        var browse = ActionButton(ui.T("Browse folders", "瀏覽資料夾"));
        var apply = ActionButton(ui.T("Apply slideshow", "套用投影片"));
        var reload = ActionButton(ui.T("Reload settings", "重新讀取設定"));
        var shuffle = new CheckBox { Content = ui.T("Shuffle", "隨機播放"), MinHeight = 48,
            VerticalContentAlignment = VerticalAlignment.Center };
        shuffle.SetResourceReference(Control.ForegroundProperty, "InkBrush");
        var interval = Picker(ui.T("Change picture every", "切換圖片間隔"));
        var monitors = Picker(ui.T("Slideshow display", "投影片顯示器"));
        var next = ActionButton(ui.T("Next picture", "下一張"));
        var previous = ActionButton(ui.T("Previous picture", "上一張"));
        string? selected = null;
        DesktopWallpaper.DesktopState? desktop = null;
        DesktopWallpaper.Album? album = null;
        uint[] choices = [];
        void Refresh()
        {
            selected = null;
            feedback.Text = folderName.Text = "";
            monitors.Items.Clear();
            desktop = null;
            album = null;
            try
            {
                desktop = DesktopWallpaper.Read();
                album = desktop.Album;
                current.Text = (album.Status & 4) != 0
                    ? ui.T("Disabled in this remote session.", "遙距工作階段已停用投影片。")
                    : album.Running ? ui.T("Slideshow enabled", "投影片已啟用") : ui.T("Slideshow off", "投影片已關閉");
                folderName.Text = album.Folder == null
                    ? ui.T("No single album folder reported", "未能讀取單一相簿資料夾")
                    : new DirectoryInfo(album.Folder).Name;
                SortedSet<uint> ticks = [60_000, 600_000, 1_800_000, 3_600_000, 21_600_000, 86_400_000];
                if (album.Interval > 0) ticks.Add(album.Interval);
                choices = ticks.ToArray();
                interval.ItemsSource = choices.Select(tick => tick % 60_000 == 0
                    ? ui.T($"{tick / 60_000} minutes", $"{tick / 60_000} 分鐘")
                    : $"{tick / 1000d:0.###} s").ToArray();
                interval.SelectedIndex = Math.Max(0, Array.IndexOf(choices, album.Interval));
                shuffle.IsChecked = album.Shuffle;
                if (!desktop.CanEdit)
                    feedback.Text = ui.T("The album or displays could not be identified. Use Windows Settings.",
                        "未能識別相簿或者顯示器，請用 Windows 設定。");
                else if (album.Running)
                {
                    int number = 0;
                    foreach (var output in desktop.Outputs)
                    {
                        number++;
                        monitors.Items.Add(new ComboBoxItem
                        {
                            Content = ui.T($"Output {number}", $"輸出 {number}"), Tag = output.Id
                        });
                    }
                    monitors.SelectedIndex = 0;
                }
            }
            catch (Exception)
            {
                album = null;
                current.Text = ui.T("Windows did not return slideshow settings. Reload to retry.",
                    "未能讀取投影片設定，請重新讀取。");
            }
            bool available = album != null && desktop?.CanEdit == true;
            browse.IsEnabled = interval.IsEnabled = shuffle.IsEnabled = available;
            apply.IsEnabled = available && album!.Running;
            monitors.IsEnabled = previous.IsEnabled = next.IsEnabled = available && album?.Running == true;
        }

        void Choose(string path)
        {
            try
            {
                if (desktop?.CanEdit != true) return;
                if (!Path.IsPathFullyQualified(path) || path.StartsWith(@"\\") ||
                    new DriveInfo(Path.GetPathRoot(path)!).DriveType != DriveType.Fixed ||
                    !Directory.EnumerateFiles(path).Take(2000).Any(file =>
                        Path.GetExtension(file).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png" or ".bmp"))
                    throw new InvalidDataException();
                selected = path;
                folderName.Text = new DirectoryInfo(path).Name;
                feedback.Text = ui.T("Pending album. Applying replaces the desktop background on all displays.",
                    "相簿未套用。套用後會取代所有顯示器嘅桌面背景。");
                apply.IsEnabled = true;
            }
            catch (Exception)
            {
                feedback.Text = ui.T("Choose a local folder with a JPG, PNG or BMP among the first 2,000 files.",
                    "請揀一個本機資料夾，首 2,000 個檔案要有 JPG、PNG 或 BMP。");
            }
        }

        browse.AllowDrop = true;
        browse.DragOver += (_, e) =>
        {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        };
        browse.Drop += (_, e) =>
        {
            e.Handled = true;
            if (e.Data.GetData(DataFormats.FileDrop) is string[] { Length: 1 } files) Choose(files[0]);
            else feedback.Text = ui.T("Drop one folder.", "請拖入一個資料夾。");
        };
        browse.Click += (_, _) =>
        {
            var dialog = new OpenFolderDialog { AddToRecent = false, Multiselect = false };
            if (dialog.ShowDialog(Window.GetWindow(browse)) == true) Choose(dialog.FolderName);
        };
        apply.Click += (_, _) =>
        {
            if (SystemParameters.HighContrast || desktop is not { CanEdit: true } || album == null ||
                interval.SelectedIndex < 0) return;
            var requested = selected;
            var tick = choices[interval.SelectedIndex];
            var random = shuffle.IsChecked == true;
            bool accepted = false;
            try
            {
                if (requested == null ? album.Running : Directory.Exists(requested))
                    accepted = DesktopWallpaper.ApplyAlbum(desktop, requested, tick, random);
            }
            catch (Exception) { /* Refresh after a partial update. */ }
            Refresh();
            bool confirmed = accepted && album is { Running: true } && album.Interval == tick &&
                album.Shuffle == random && (requested == null ||
                    string.Equals(album.Folder, requested, StringComparison.OrdinalIgnoreCase));
            ui.Report(confirmed ? ui.T("Slideshow confirmed.", "已確認投影片設定。")
                : ui.T("The desktop changed or could not be confirmed. Check the album and timing before retrying.", "桌面已變更或者未能確認，請檢查相簿同時間再試。"));
        };
        void Advance(bool forward)
        {
            if (SystemParameters.HighContrast || desktop == null ||
                monitors.SelectedItem is not ComboBoxItem { Tag: string id }) return;
            try
            {
                if (!DesktopWallpaper.Advance(desktop, id, forward))
                {
                    ui.Report(ui.T("The album or display changed. Reload and choose the output again.",
                        "相簿或者顯示器已變更，請重新讀取再揀輸出。"));
                    return;
                }
                ui.Report(ui.T("Picture change requested.", "已要求更換圖片。"));
            }
            catch (Exception) { ui.Report(ui.T("Could not change the picture. Reload to retry.", "未能更換圖片，請重新讀取。")); }
        }
        next.Click += (_, _) => Advance(true);
        previous.Click += (_, _) => Advance(false);
        reload.Click += (_, _) => Refresh();
        Refresh();
        page.Children.Add(ui.Section(title, current, folderName, Note(ui.T("Drop one folder on Browse folders.",
            "可以將一個資料夾拖到瀏覽按鈕。")), browse, feedback, Label(ui.T("Change picture every", "切換圖片間隔")),
            interval, shuffle, apply, reload));
        page.Children.Add(ui.Section(ui.T("Playback", "播放"), Note(ui.T("Output order follows the Windows wallpaper service.",
            "輸出次序跟 Windows 桌布服務。")), monitors, previous, next));
        return page;
    }
}
