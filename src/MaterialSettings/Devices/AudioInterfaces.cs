using System.Runtime.InteropServices;

namespace MaterialSettings.Devices;

// Uncalled slots retain native vtable order. HRESULTs translate to COMException.
[ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
internal class AudioDevices { }

[ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IAudioDevices
{
    void EnumAudioEndpoints(int flow, uint mask, out IAudioEndpoints endpoints);
    void GetDefaultAudioEndpoint(int flow, int role, out IAudioDevice endpoint);
    void GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IAudioDevice endpoint);
}

[ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IAudioEndpoints
{
    void GetCount(out uint count);
    void Item(uint index, out IAudioDevice endpoint);
}

[ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IAudioDevice
{
    void Activate(in Guid iid, uint context, nint parameters, [MarshalAs(UnmanagedType.IUnknown)] out object service);
    void OpenPropertyStore(uint access, out IDeviceProperties store);
    void GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);
    void GetState(out uint state);
}

internal static class AudioServices
{
    internal static T Open<T>(this IAudioDevice endpoint) where T : class
    {
        Guid iid = typeof(T).GUID;
        endpoint.Activate(in iid, 23, 0, out object service);
        if (service is T typed) return typed;
        Marshal.ReleaseComObject(service);
        throw new InvalidCastException();
    }
}

[ComImport, Guid("1BE09788-6894-4089-8586-9A2A6C265AC5"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IEndpointDirection
{
    void GetDataFlow(out int flow);
}

[ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IDeviceLevel
{
    void RegisterControlChangeNotify();
    void UnregisterControlChangeNotify();
    void GetChannelCount();
    void SetMasterVolumeLevel();
    void SetMasterVolumeLevelScalar(float scalar, nint context);
    void GetMasterVolumeLevel();
    void GetMasterVolumeLevelScalar(out float scalar);
    void SetChannelVolumeLevel();
    void SetChannelVolumeLevelScalar();
    void GetChannelVolumeLevel();
    void GetChannelVolumeLevelScalar();
    void SetMute([MarshalAs(UnmanagedType.Bool)] bool mute, nint context);
    void GetMute([MarshalAs(UnmanagedType.Bool)] out bool mute);
}

[ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IDeviceProperties
{
    void GetCount();
    void GetAt();
    void GetValue(in AudioPropertyKey key, out AudioPropertyValue value);
}

[StructLayout(LayoutKind.Sequential)]
internal struct AudioPropertyKey
{
    internal Guid Format;
    internal uint Id;
}

// The PROPVARIANT union starts at byte eight and occupies two pointer widths.
[StructLayout(LayoutKind.Sequential)]
internal struct AudioPropertyValue
{
    internal ushort Type;
    internal ushort Reserved1, Reserved2, Reserved3;
    internal nint Pointer, Extra;
}

[ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISessionManager
{
    void GetAudioSessionControl();
    void GetSimpleAudioVolume();
    void GetSessionEnumerator(out IPlaybackSessions sessions);
}

[ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPlaybackSessions
{
    void GetCount(out int count);
    void GetSession(int index, out IPlaybackSession session);
}

[ComImport, Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPlaybackSession
{
    void GetState(out int state);
    void GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string displayName);
}

[ComImport, Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPlaybackIdentity
{
    void GetState();
    void GetDisplayName();
    void SetDisplayName();
    void GetIconPath();
    void SetIconPath();
    void GetGroupingParam();
    void SetGroupingParam();
    void RegisterAudioSessionNotification();
    void UnregisterAudioSessionNotification();
    void GetSessionIdentifier();
    void GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string instance);
    void GetProcessId(out uint pid);
    [PreserveSig] int IsSystemSoundsSession();
}

[ComImport, Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISessionLevel
{
    void SetMasterVolume(float level, nint context);
    void GetMasterVolume(out float level);
    void SetMute([MarshalAs(UnmanagedType.Bool)] bool mute, nint context);
    void GetMute([MarshalAs(UnmanagedType.Bool)] out bool mute);
}
