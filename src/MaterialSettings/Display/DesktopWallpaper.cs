using System.Runtime.InteropServices;

namespace MaterialSettings.Display;

internal static partial class DesktopWallpaper
{
    // IDesktopWallpaper, in Windows SDK vtable order through GetStatus.
    [ComImport, Guid("B92B56A9-8B55-4E14-9A89-0199BBB6F93B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IWallpaper
    {
        void SetWallpaper(IntPtr monitor, [MarshalAs(UnmanagedType.LPWStr)] string path);
        [PreserveSig] int GetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string monitor, [MarshalAs(UnmanagedType.LPWStr)] out string path);
        void GetMonitorDevicePathAt(uint index, [MarshalAs(UnmanagedType.LPWStr)] out string id);
        void GetMonitorDevicePathCount(out uint count);
        [PreserveSig] int GetMonitorRECT([MarshalAs(UnmanagedType.LPWStr)] string id, out Rect rect);
        void SetBackgroundColor(uint color);
        void GetBackgroundColor(out uint color);
        void SetPosition(int position);
        void GetPosition(out int position);
        void SetSlideshow([MarshalAs(UnmanagedType.Interface)] IShellItems items);
        void GetSlideshow([MarshalAs(UnmanagedType.Interface)] out IShellItems items);
        void SetSlideshowOptions(uint flags, uint milliseconds);
        void GetSlideshowOptions(out uint flags, out uint milliseconds);
        void AdvanceSlideshow([MarshalAs(UnmanagedType.LPWStr)] string? monitor, int direction);
        void GetStatus(out uint status);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect { public int Left, Top, Right, Bottom; }

    private static T Use<T>(Func<IWallpaper, T> action)
    {
        var type = Type.GetTypeFromCLSID(new Guid("C2CF3110-460E-4FC1-B9D0-8A1C0C9CC4BD"), true)!;
        var wallpaper = (IWallpaper)Activator.CreateInstance(type)!;
        try { return action(wallpaper); }
        finally { Marshal.ReleaseComObject(wallpaper); }
    }

    public static uint ReadColor() => Use(api =>
    {
        api.GetBackgroundColor(out uint color);
        return color;
    });

    public static void SetColor(uint color) => Use(api =>
    {
        api.SetBackgroundColor(color);
        return true;
    });

    internal static bool Apply(string path, int position, DesktopState previous) => Use(api =>
    {
        if (position is < 0 or > 5 || string.IsNullOrWhiteSpace(path)) return false;
        if (!previous.MatchesDraft(ReadState(api))) return false;
        api.SetWallpaper(IntPtr.Zero, path);
        var actual = ReadState(api);
        if (!previous.ConfirmsPicture(actual, path, previous.Fit)) return false;
        if (position == previous.Fit) return true;

        // Do not overwrite a concurrent edit with a blind rollback.
        if (!actual.MatchesDraft(ReadState(api))) return false;
        api.SetPosition(position);
        return previous.ConfirmsPicture(ReadState(api), path, position);
    });
}
