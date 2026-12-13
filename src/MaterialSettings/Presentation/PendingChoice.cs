using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings.Presentation;

internal static class PendingChoice
{
    // Opening the list, using the arrow keys and automation selection never invoke a setter.
    internal static Grid Create(string id, int current, string label, IReadOnlyList<string> items,
        string applyLabel, Action<int> preview, Func<int, Task> submit, bool narrow)
    {
        var picker = Combo(label, items, current).Named(label, "Choice." + id);
        var apply = Button(applyLabel, async () =>
        {
            var draft = picker.SelectedIndex;
            if (draft >= 0 && draft < items.Count && draft != current) await submit(draft);
        }, null, "Apply." + id);
        apply.Named(applyLabel + " " + label);
        apply.IsEnabled = false;
        apply.MinHeight = picker.MinHeight = 48;
        picker.SelectionChanged += (_, _) =>
        {
            int selected = picker.SelectedIndex;
            apply.IsEnabled = selected >= 0 && selected != current;
            if (selected >= 0) preview(selected);
        };
        picker.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.Escape || picker.IsDropDownOpen || picker.SelectedIndex == current) return;
            picker.SelectedIndex = current;
            e.Handled = true;
        };
        if (!narrow) return Columns(picker, apply.Space(12));
        var panel = new Grid();
        panel.RowDefinitions.Add(new() { Height = GridLength.Auto });
        panel.RowDefinitions.Add(new() { Height = GridLength.Auto });
        Grid.SetRow(apply, 1);
        panel.Children.Add(picker);
        panel.Children.Add(apply.Space(t: 8));
        return panel;
    }
}
