using System.Runtime.InteropServices;

namespace MaterialSettings.Display;

internal sealed record ScreenInfo(string Source, int X, int Y, int Width, int Height, int Rate,
    int Bits, int Rotation, bool Primary, SortedDictionary<string, SortedSet<int>> Modes)
{
    public string Resolution => $"{Width} × {Height}";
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
            var modes = new SortedDictionary<string, SortedSet<int>>();
            for (int index = 0; ; ++index)
            {
                var mode = new Mode { Size = 220 };
                if (!EnumDisplaySettingsW(device.Name, index, ref mode)) break;
                if (mode.Bits != current.Bits || mode.Rotation != current.Rotation ||
                    (mode.Flags & 2) != 0 || mode.Rate <= 1) continue;
                var key = $"{mode.Width} × {mode.Height}";
                if (!modes.TryGetValue(key, out var rates)) modes[key] = rates = [];
                rates.Add(mode.Rate);
            }
            result.Add(new(device.Name, current.X, current.Y, current.Width, current.Height,
                current.Rate, current.Bits, current.Rotation, (device.State & 4) != 0, modes));
        }
        return result;
    }
}
