using System.Runtime.InteropServices;

namespace MaterialSettings.Display;

internal static partial class DesktopWallpaper
{
    // IDesktopWallpaper, in Windows SDK vtable order through GetPosition.
    [ComImport, Guid("B92B56A9-8B55-4E14-9A89-0199BBB6F93B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IWallpaper
    {
        void SetWallpaper(IntPtr monitor, [MarshalAs(UnmanagedType.LPWStr)] string path);
        [PreserveSig] int GetWallpaper(IntPtr monitor, [MarshalAs(UnmanagedType.LPWStr)] out string path);
        void GetMonitorDevicePathAt(uint index, [MarshalAs(UnmanagedType.LPWStr)] out string id);
        void GetMonitorDevicePathCount(out uint count);
        void GetMonitorRECT([MarshalAs(UnmanagedType.LPWStr)] string id, out Rect rect);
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

    public static (string? Path, int Fit) Read() => Use(api =>
    {
        api.GetPosition(out int fit);
        int result = api.GetWallpaper(IntPtr.Zero, out string path);
        Marshal.ThrowExceptionForHR(result);
        return (result == 0 ? path : null, fit);
    });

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

    public static void Apply(string path, int position, int previous) => Use(api =>
    {
        if (position is < 0 or > 5) throw new ArgumentOutOfRangeException(nameof(position));
        api.GetPosition(out int actual);
        if (actual != previous) throw new InvalidOperationException();
        if (position != previous) api.SetPosition(position);
        try { api.SetWallpaper(IntPtr.Zero, path); }
        catch
        {
            if (position != previous) api.SetPosition(previous);
            throw;
        }
        return true;
    });
}
