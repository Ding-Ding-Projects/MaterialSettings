using System.Runtime.InteropServices;

namespace MaterialSettings.Display;

internal static partial class DesktopWallpaper
{
    [ComImport, Guid("B63EA76D-1F85-456F-A19C-48159EFA858B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellItems
    {
        void BindToHandler(IntPtr context, ref Guid handler, ref Guid iid, out IntPtr result);
        void GetPropertyStore(uint flags, ref Guid iid, out IntPtr result);
        void GetPropertyDescriptionList(IntPtr key, ref Guid iid, out IntPtr result);
        void GetAttributes(uint flags, uint mask, out uint attributes);
        void GetCount(out uint count);
        void GetItemAt(uint index, [MarshalAs(UnmanagedType.Interface)] out IShellItem item);
    }

    [ComImport, Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellItem
    {
        void BindToHandler(IntPtr context, ref Guid handler, ref Guid iid, out IntPtr result);
        void GetParent(out IntPtr parent);
        void GetDisplayName(uint format, [MarshalAs(UnmanagedType.LPWStr)] out string path);
    }

    [DllImport("shell32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, PreserveSig = false)]
    private static extern void SHParseDisplayName(string path, IntPtr context, out IntPtr item,
        uint attributes, IntPtr result);

    [DllImport("shell32.dll", ExactSpelling = true, PreserveSig = false)]
    private static extern void SHCreateShellItemArrayFromIDLists(uint count, IntPtr[] items,
        [MarshalAs(UnmanagedType.Interface)] out IShellItems array);

    internal sealed record Album(uint Status, uint Interval, bool Shuffle, string? Folder)
    {
        public bool Running => (Status & 7) == 3;
    }

    internal static Album ReadAlbum() => Use(api =>
    {
        api.GetStatus(out uint status);
        api.GetSlideshowOptions(out uint flags, out uint tick);
        string? folder = null;
        if ((status & 2) != 0)
        {
            try
            {
                api.GetSlideshow(out var items);
                if (items != null)
                {
                    try
                    {
                        items.GetCount(out uint count);
                        if (count == 1)
                        {
                            items.GetItemAt(0, out var item);
                            try
                            {
                                item.GetDisplayName(0x80058000, out string path);
                                if (System.IO.Path.IsPathFullyQualified(path) &&
                                    !path.StartsWith(@"\\") && System.IO.Directory.Exists(path)) folder = path;
                            }
                            finally { Marshal.ReleaseComObject(item); }
                        }
                    }
                    finally { Marshal.ReleaseComObject(items); }
                }
            }
            catch (COMException) { /* A virtual collection may have no file system path. */ }
        }
        return new Album(status, tick, (flags & 1) != 0, folder);
    });

    internal static void ApplyAlbum(string? folder, uint interval, bool shuffle) => Use(api =>
    {
        if (folder != null)
        {
            SHParseDisplayName(folder, IntPtr.Zero, out var item, 0, IntPtr.Zero);
            try
            {
                SHCreateShellItemArrayFromIDLists(1, new[] { item }, out var items);
                try { api.SetSlideshow(items); }
                finally { Marshal.ReleaseComObject(items); }
            }
            finally { Marshal.FreeCoTaskMem(item); }
        }
        api.SetSlideshowOptions(shuffle ? 1u : 0u, interval);
        return true;
    });

    internal static void Advance(uint? monitor, bool forward) => Use(api =>
    {
        string? id = null;
        if (monitor.HasValue)
            api.GetMonitorDevicePathAt(monitor.Value, out id);
        api.AdvanceSlideshow(id, forward ? 0 : 1);
        return true;
    });

    internal static uint MonitorCount() => Use(api =>
    {
        api.GetMonitorDevicePathCount(out uint count);
        return count;
    });
}
