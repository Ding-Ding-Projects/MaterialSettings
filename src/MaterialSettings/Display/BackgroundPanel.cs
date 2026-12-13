using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using static MaterialSettings.Display.PanelView;

namespace MaterialSettings.Display;

internal static class BackgroundPanel
{
    public static FrameworkElement Create(PanelView ui, bool lockPreview = false)
    {
        string title = lockPreview ? ui.T("Lock screen preview", "鎖定畫面預覽") : ui.T("Desktop picture", "桌面圖片");
        if (SystemParameters.HighContrast && !lockPreview)
            return ui.Section(title, Note(ui.T("Desktop pictures may be hidden by high contrast. Changes are disabled.",
                "高對比模式可能會隱藏桌面圖片，暫時唔可以更改。")));
        if (ui.Private)
            return ui.Section(title, Note(ui.T("Privacy mode hides personal pictures and disables changes.",
                "私隱模式會隱藏個人圖片，亦唔可以更改設定。")));
        var preview = new Image { Stretch = Stretch.UniformToFill };
        var frame = new Border
        {
            CornerRadius = new CornerRadius(14), Padding = new Thickness(8),
            Height = ui.Narrow ? 150 : 228, Margin = new Thickness(0, 8, 0, 8),
            Child = preview, AllowDrop = true
        };
        frame.SetResourceReference(Border.BackgroundProperty, "SubtleBrush");
        var state = Note("");
        var feedback = Label("");
        var browse = ActionButton(ui.T("Browse pictures", "瀏覽圖片"));
        var apply = ActionButton(ui.T("Apply to all displays", "套用到所有顯示器"));
        var reset = ActionButton(ui.T("Reload current picture", "重新讀取目前圖片"));
        string fitTitle = ui.T("Picture placement", "圖片擺位");
        var fit = Picker(fitTitle);
        fit.ItemsSource = new[] { ui.T("Center", "置中"), ui.T("Tile", "並排"), ui.T("Stretch", "伸展"),
            ui.T("Fit", "調整至適合大小"), ui.T("Fill", "填滿"), ui.T("Span", "跨螢幕") };
        string? candidate = null;
        DesktopWallpaper.DesktopState? previous = null;
        (long Size, DateTime Modified) version = default;

        void Update()
        {
            preview.Stretch = lockPreview ? Stretch.UniformToFill : fit.SelectedIndex switch
            {
                2 => Stretch.Fill, 4 => Stretch.UniformToFill, _ => Stretch.Uniform
            };
            apply.IsEnabled = candidate != null && previous?.CanEdit == true && fit.SelectedIndex >= 0;
        }

        void Choose(string path, bool current)
        {
            try
            {
                var file = LocalPicture(path);
                using var stream = file.OpenRead();
                var decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
                var first = decoder.Frames[0];
                if (first.PixelWidth * (long)first.PixelHeight > 80_000_000) throw new InvalidDataException();
                stream.Position = 0;
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.DecodePixelWidth = Math.Min(960, first.PixelWidth);
                image.StreamSource = stream;
                image.EndInit();
                image.Freeze();
                preview.Source = image;
                candidate = path;
                version = (file.Length, file.LastWriteTimeUtc);
                state.Text = (current ? ui.T("Current", "目前") : ui.T("Preview", "預覽")) + "  ·  " + file.Name;
                feedback.Text = "";
                Update();
            }
            catch (Exception)
            {
                feedback.Text = ui.T("Choose one readable local JPG, PNG or BMP up to 40 MB and 80 megapixels.",
                    "請揀一張可讀取嘅本機 JPG、PNG 或 BMP，最多 40 MB 同 8,000 萬像素。");
            }
        }

        void Reload()
        {
            candidate = null;
            previous = null;
            preview.Source = null;
            state.Text = feedback.Text = "";
            fit.SelectedIndex = -1;
            try
            {
                var info = DesktopWallpaper.Read();
                previous = info;
                if (!info.CanEdit)
                    state.Text = ui.T("The desktop or album could not be identified. Use Windows Settings.",
                        "未能識別桌面或者相簿，請用 Windows 設定。");
                else if (string.IsNullOrEmpty(info.SharedPicture))
                    state.Text = ui.T("No single picture is available for all displays.", "所有顯示器未有共用同一張圖片。");
                else Choose(info.SharedPicture, true);
                if (info.CanEdit) fit.SelectedIndex = info.Fit;
            }
            catch (Exception)
            {
                state.Text = ui.T("Windows did not provide desktop settings. Reload to retry.",
                    "Windows 未能提供桌面設定，請重新讀取。");
            }
            browse.IsEnabled = frame.AllowDrop = fit.IsEnabled = previous?.CanEdit == true;
            Update();
        }

        frame.DragOver += (_, e) =>
        {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        };
        frame.Drop += (_, e) =>
        {
            e.Handled = true;
            if (e.Data.GetData(DataFormats.FileDrop) is string[] { Length: 1 } files) Choose(files[0], false);
            else feedback.Text = ui.T("Drop one picture at a time.", "每次請放低一張圖片。");
        };
        browse.Click += (_, _) =>
        {
            var picker = new OpenFileDialog
            {
                Filter = "JPG, PNG, BMP|*.jpg;*.jpeg;*.png;*.bmp",
                CheckFileExists = true, AddToRecent = false
            };
            if (picker.ShowDialog(Window.GetWindow(browse)) == true) Choose(picker.FileName, false);
        };
        if (lockPreview)
        {
            preview.Stretch = Stretch.UniformToFill;
            return ui.Section(title, Note(ui.T("Browse or drop an image to try a center crop. Windows manages the lock screen and status widgets.",
                "瀏覽或者拖入圖片試吓置中裁剪。鎖定畫面同狀態小工具由 Windows 管理。")), frame, state, feedback, browse,
                Note(ui.T("Preview only. The current lock screen image is not read or changed.", "只供預覽，唔會讀取或者更改現有鎖定畫面圖片。")));
        }
        reset.Click += (_, _) => Reload();
        fit.SelectionChanged += (_, _) => Update();
        apply.Click += (_, _) =>
        {
            if (SystemParameters.HighContrast || candidate == null || previous is not { CanEdit: true }) return;
            string requested = candidate;
            int placement = fit.SelectedIndex;
            bool confirmed = false;
            try
            {
                var file = LocalPicture(requested);
                if ((file.Length, file.LastWriteTimeUtc) != version)
                {
                    feedback.Text = ui.T("The file changed. Choose it again.", "檔案已更改，請再揀一次。");
                    return;
                }
                confirmed = DesktopWallpaper.Apply(requested, placement, previous);
            }
            catch (Exception) { /* Reload the actual state even after a partial change. */ }
            Reload();
            ui.Report(confirmed ? ui.T("Desktop picture confirmed.", "已確認桌面圖片。")
                : ui.T("The desktop changed or could not be confirmed. Review all displays and choose again.", "桌面已變更或者未能確認，請檢查所有顯示器再揀一次。"));
        };
        Reload();
        return ui.Section(title,
            Note(ui.T("Drop a picture on the preview or browse. The preview shows the image, not the exact monitor layout.",
                "將圖片拖到預覽區或者瀏覽檔案。預覽只顯示圖片，實際排列視乎顯示器。")),
            frame, state, feedback, browse, Label(fitTitle), fit,
            Note(ui.T("Applying one picture replaces separate backgrounds or a slideshow across all displays.",
                "套用一張圖片會取代所有顯示器嘅個別背景或者幻燈片。")), apply, reset);
    }

    private static FileInfo LocalPicture(string path)
    {
        if (!Path.IsPathFullyQualified(path) || path.StartsWith(@"\\") ||
            new DriveInfo(Path.GetPathRoot(path)!).DriveType != DriveType.Fixed ||
            Path.GetExtension(path).ToLowerInvariant() is not (".jpg" or ".jpeg" or ".png" or ".bmp"))
            throw new InvalidDataException();
        var file = new FileInfo(path);
        if (file.Length is <= 0 or > 40_000_000) throw new InvalidDataException();
        return file;
    }
}
