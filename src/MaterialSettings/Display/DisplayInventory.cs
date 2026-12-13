using System.Runtime.InteropServices;

namespace MaterialSettings.Display;

internal sealed record ScreenInfo(string Source, int X, int Y, int Width, int Height, int Rate,
    int Bits, int Rotation, bool Primary, Dictionary<PixelSize, SortedSet<int>> Modes, string? OutputSet = null)
{
    public PixelSize Resolution => new(Width, Height);
}

internal static class DisplayInventory
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct Device
    {
        public int Size;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
        public int State;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key;
    }

    // DEVMODEW uses the display form of the union beginning at byte 76.
    [StructLayout(LayoutKind.Explicit, Size = 220)]
    private struct Mode
    {
        [FieldOffset(68)] public ushort Size;
        [FieldOffset(70)] public ushort DriverExtra;
        [FieldOffset(72)] public uint Fields;
        [FieldOffset(76)] public int X;
        [FieldOffset(80)] public int Y;
        [FieldOffset(84)] public int Rotation;
        [FieldOffset(168)] public int Bits;
        [FieldOffset(172)] public int Width;
        [FieldOffset(176)] public int Height;
        [FieldOffset(180)] public int Flags;
        [FieldOffset(184)] public int Rate;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern bool EnumDisplayDevicesW(string? name, int index, ref Device device, int flags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern bool EnumDisplaySettingsW(string name, int index, ref Mode mode);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern bool EnumDisplaySettingsExW(string name, int index, ref Mode mode, uint flags);

    // The only native validation path is CDS_TEST. Never apply, reset or persist a mode.
    private const uint CDS_TEST = 0x00000002;

    [DllImport("user32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    private static extern int ChangeDisplaySettingsExW(string device, [In] ref Mode mode,
        IntPtr reserved, uint flags, IntPtr parameters);

    private static IEnumerable<Mode> ProgressiveModes(string device, int depth, int rotation)
    {
        // Some drivers expose modes only with EDS_ROTATEDMODE. Keep the current
        // orientation and color depth in both paths and never request raw modes.
        foreach (uint flags in new uint[]{0, 2})
        {
            bool any = false;
            for (int index = 0; index < 16384; ++index)
            {
                var mode = new Mode { Size = 220 };
                if (!EnumDisplaySettingsExW(device, index, ref mode, flags)) break;
                if (mode.Bits != depth || mode.Rotation != rotation || (mode.Flags & 2) != 0 ||
                    mode.Width <= 0 || mode.Height <= 0 || mode.Rate <= 1) continue;
                any = true;
                yield return mode;
            }
            if (any) yield break;
        }
    }

    // A display name can be reused after a hot plug. Include the active monitor
    // interfaces on the same desktop source, including multiple mirrored outputs.
    private static string? ActiveOutputs(string source)
    {
        var ids = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < 64; i++)
        {
            var monitor = new Device { Size = Marshal.SizeOf<Device>() };
            if (!EnumDisplayDevicesW(source, i, ref monitor, 1))
                return ids.Count == 0 ? null : string.Join("\n", ids);
            if ((monitor.State & 1) == 0) continue;
            if (string.IsNullOrWhiteSpace(monitor.Id) || monitor.Id.Length >= 127 || !ids.Add(monitor.Id))
                return null;
        }
        return null;
    }

    internal static int? CheckMode(ScreenInfo screen, PixelSize size, int rate)
    {
        if (string.IsNullOrWhiteSpace(screen.Source) || screen.OutputSet == null ||
            !screen.Modes.TryGetValue(size, out var rates) || !rates.Contains(rate)) return null;
        var active = new Mode { Size = 220 };
        if (!EnumDisplaySettingsW(screen.Source, -1, ref active) || active.X != screen.X ||
            active.Y != screen.Y || active.Bits != screen.Bits || active.Rotation != screen.Rotation ||
            active.Width != screen.Width || active.Height != screen.Height || active.Rate != screen.Rate)
            return null;

        // Use the complete structure from a fresh driver enumeration, including the original flags.
        const uint required = 0x00040000 | 0x00080000 | 0x00100000 | 0x00400000;
        foreach (var mode in ProgressiveModes(screen.Source, active.Bits, active.Rotation))
        {
            if (mode.Width != size.Width || mode.Height != size.Height || mode.Rate != rate ||
                mode.Size != 220 || mode.DriverExtra != 0 || (mode.Fields & required) != required)
                continue;
            var candidate = mode;
            if (ActiveOutputs(screen.Source) != screen.OutputSet) return null;
            int result = ChangeDisplaySettingsExW(screen.Source, ref candidate, IntPtr.Zero, CDS_TEST, IntPtr.Zero);
            return ActiveOutputs(screen.Source) == screen.OutputSet ? result : null;
        }
        return null;
    }

    public static List<ScreenInfo> Read()
    {
        List<ScreenInfo> result = [];
        for (int i = 0; ; ++i)
        {
            var device = new Device { Size = Marshal.SizeOf<Device>() };
            if (!EnumDisplayDevicesW(null, i, ref device, 0)) break;
            if ((device.State & 1) == 0 || (device.State & 8) != 0) continue;
            var current = new Mode { Size = 220 };
            if (!EnumDisplaySettingsW(device.Name, -1, ref current) ||
                current.Width <= 0 || current.Height <= 0) continue;
            var modes = new Dictionary<PixelSize, SortedSet<int>>();
            foreach (var mode in ProgressiveModes(device.Name, current.Bits, current.Rotation))
            {
                var key = new PixelSize(mode.Width, mode.Height);
                if (!modes.TryGetValue(key, out var rates)) modes[key] = rates = [];
                rates.Add(mode.Rate);
            }
            result.Add(new(device.Name, current.X, current.Y, current.Width, current.Height,
                current.Rate, current.Bits, current.Rotation, (device.State & 4) != 0, modes, ActiveOutputs(device.Name)));
        }
        return result;
    }
}
