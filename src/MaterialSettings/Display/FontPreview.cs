using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using static MaterialSettings.Display.PanelView;

namespace MaterialSettings.Display;

internal static class FontPreview
{
    public static FrameworkElement Create(PanelView ui)
    {
        var page = new StackPanel();
        string title = ui.T("Installed families", "已安裝字型系列");
        if (ui.Private)
            return ui.Section(title, Note(ui.T("Privacy mode hides your font collection.",
                "私隱模式會隱藏已安裝嘅字型。")));
        FontFamily[] families;
        try
        {
            families = Fonts.SystemFontFamilies.OrderBy(f => f.Source, StringComparer.CurrentCultureIgnoreCase).ToArray();
        }
        catch (Exception)
        {
            return ui.Section(title, Note(ui.T("Font enumeration is unavailable.", "未能讀取字型清單。")));
        }
        string find = ui.T("Find a family", "尋找字型系列");
        var query = Input(find, 100);
        var count = Note("");
        var list = Picker(title);
        var styles = Picker(ui.T("Typeface", "字款"));
        var sample = Input(ui.T("Sample text", "範例文字"), 160);
        sample.Text = ui.T("Near the bay · 0123456789", "維港兩岸嘅夜色 · 0123456789");
        var size = Picker(ui.T("Text size", "文字大小"));
        var sizes = new[] { 14, 18, 24, 32, 42, 56, 72 };
        size.ItemsSource = sizes.Select(s => $"{s} DIP").ToArray();
        size.SelectedIndex = 3;
        var preview = Label(sample.Text, 32);
        var description = Note("");
        Typeface[] faces = [];
        void Show()
        {
            if (styles.SelectedIndex < 0 || styles.SelectedIndex >= faces.Length) return;
            var face = faces[styles.SelectedIndex];
            preview.FontFamily = face.FontFamily;
            preview.FontStyle = face.Style;
            preview.FontWeight = face.Weight;
            preview.FontStretch = face.Stretch;
            preview.Text = sample.Text;
            preview.FontSize = sizes[size.SelectedIndex];
        }
        void Select()
        {
            preview.Text = description.Text = "";
            styles.ItemsSource = null;
            if (list.SelectedItem is not FontFamily selected) return;
            try
            {
                faces = selected.GetTypefaces().ToArray();
                styles.ItemsSource = faces.Select(f => f.FaceNames.Values.FirstOrDefault() ??
                    $"{f.Style} {f.Weight}").ToArray();
                if (faces.Length == 0) throw new InvalidOperationException();
                styles.SelectedIndex = Math.Max(0, Array.FindIndex(faces,
                    f => f.Style == FontStyles.Normal && f.Weight == FontWeights.Normal));
                description.Text = selected.Source;
            }
            catch (Exception)
            {
                description.Text = ui.T("No readable typeface in this family.", "呢個系列冇可讀取嘅字款。");
            }
        }
        void Filter()
        {
            string needle = query.Text.Trim();
            var matches = families.Where(f => f.Source.Contains(needle, StringComparison.CurrentCultureIgnoreCase)).ToArray();
            count.Text = ui.T($"{matches.Length} of {families.Length} families", $"共 {families.Length} 個系列，符合 {matches.Length} 個");
            var previous = list.SelectedItem as FontFamily;
            list.ItemsSource = matches;
            if (matches.Length != 0)
                list.SelectedIndex = Math.Max(0, Array.IndexOf(matches, previous));
            else Select();
        }
        list.DisplayMemberPath = "Source";
        list.SelectionChanged += (_, _) => Select();
        styles.SelectionChanged += (_, _) => Show();
        size.SelectionChanged += (_, _) => Show();
        sample.TextChanged += (_, _) => Show();
        query.TextChanged += (_, _) => Filter();
        Filter();
        page.Children.Add(ui.Section(title, Label(find), query, count, list, styles));
        page.Children.Add(ui.Section(ui.T("Try your own text", "試吓自己嘅文字"), sample, size, description, preview,
            Note(ui.T("Windows may substitute missing characters. Nothing is installed or saved.",
                "Windows 可能會用其他字型顯示缺少嘅字元。唔會安裝或者儲存任何內容。"))));
        return page;
    }
}
