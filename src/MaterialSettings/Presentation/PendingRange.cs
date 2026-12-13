using MaterialSettings.Platform;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings.Presentation;

internal static class PendingRange
{
    public static Grid Create(SystemSetting setting, int current, string name, string applyLabel,
        Action<int> preview, Func<int, Task> submit, bool narrow)
    {
        var slider = new Slider
        {
            Minimum = setting.Minimum, Maximum = setting.Maximum, Value = current,
            TickFrequency = setting.Step, IsSnapToTickEnabled = true, SmallChange = setting.Step,
            LargeChange = Math.Max(1, (setting.Maximum - setting.Minimum) / 10),
            VerticalAlignment = VerticalAlignment.Center, MinHeight = narrow ? 48 : 40
        }.Named(name,"Range." + setting.Id);
        var apply = Button(applyLabel,async () =>
        {
            int proposed = (int)slider.Value;
            if (proposed != current) await submit(proposed);
        },null,"Apply." + setting.Id);
        apply.Named(applyLabel + " " + name);
        apply.IsEnabled = false;
        apply.MinHeight = narrow ? 48 : 40;
        slider.ValueChanged += (_,_) =>
        {
            int proposed = (int)slider.Value;
            apply.IsEnabled = proposed != current;
            preview(proposed);
        };
        slider.PreviewKeyDown += (_,args) =>
        {
            if (args.Key != Key.Escape || (int)slider.Value == current) return;
            slider.Value = current;
            args.Handled = true;
        };
        return Columns(slider,apply.Space(12));
    }
}
