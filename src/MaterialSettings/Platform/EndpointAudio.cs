using System;
using System.Runtime.InteropServices;

namespace MaterialSettings.Platform;

internal static class EndpointAudio
{
    private const int MultimediaRole = 1; // ERole.eMultimedia
    private const uint AllClassContexts = 23; // CLSCTX_ALL
    private const uint DeviceStateActive = 1;

    internal enum DataFlow { Render, Capture }

    internal static BoundSetting BindLevel(DataFlow flow) => Bind(flow, ReadLevel, WriteLevel);
    internal static BoundSetting BindMute(DataFlow flow) => Bind(flow, ReadMute, WriteMute);

    private static BoundSetting Bind(DataFlow flow, Func<IAudioEndpointVolume, int> read,
        Action<IAudioEndpointVolume, int> write)
    {
        string identity = WithEnumerator(flow, enumerator => GetDefaultIdentity(enumerator, flow));
        return new BoundSetting(identity,
            () => WithEndpoint(flow, identity, read),
            value => WithEndpoint(flow, identity, endpoint =>
            {
                write(endpoint, value);
                return 0;
            }));
    }

    private static int ReadLevel(IAudioEndpointVolume endpoint)
    {
        endpoint.GetMasterVolumeLevelScalar(out float value);
        if (!float.IsFinite(value) || value < 0f || value > 1f)
            throw new InvalidOperationException("The audio endpoint reported an invalid volume.");

        return (int)MathF.Round(value * 100f, MidpointRounding.AwayFromZero);
    }

    private static void WriteLevel(IAudioEndpointVolume endpoint, int percent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(percent);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100);
        endpoint.SetMasterVolumeLevelScalar(percent / 100f, nint.Zero);
    }

    private static int ReadMute(IAudioEndpointVolume endpoint)
    {
        endpoint.GetMute(out bool muted);
        return muted ? 1 : 0;
    }

    private static void WriteMute(IAudioEndpointVolume endpoint, int muted)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(muted);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(muted, 1);
        endpoint.SetMute(muted == 1, nint.Zero);
    }

    private static T WithEndpoint<T>(DataFlow flow, string identity, Func<IAudioEndpointVolume, T> operation) =>
        WithEnumerator(flow, enumerator =>
        {
            IMMDevice? device = null;
            IAudioEndpointVolume? volume = null;

            try
            {
                EnsureDefault(enumerator, flow, identity);
                enumerator.GetDevice(identity, out device);
                device.GetState(out uint state);
                if ((state & DeviceStateActive) == 0)
                    throw new InvalidOperationException("The selected audio endpoint is no longer active.");

                Guid volumeInterface = typeof(IAudioEndpointVolume).GUID;
                device.Activate(in volumeInterface, AllClassContexts, nint.Zero, out volume);
                EnsureDefault(enumerator, flow, identity);
                T result = operation(volume);
                EnsureDefault(enumerator, flow, identity);
                return result;
            }
            finally
            {
                Release(volume);
                Release(device);
            }
        });

    private static T WithEnumerator<T>(DataFlow flow, Func<IMMDeviceEnumerator, T> operation)
    {
        IMMDeviceEnumerator? enumerator = null;

        try
        {
            enumerator = (IMMDeviceEnumerator)new MMDeviceEnumerator();
            return operation(enumerator);
        }
        catch (COMException exception)
        {
            string direction = flow == DataFlow.Render ? "output" : "input";
            throw new InvalidOperationException(
                $"Could not access the default multimedia audio {direction} endpoint (0x{exception.HResult:X8}).");
        }
        finally
        {
            Release(enumerator);
        }
    }

    private static string GetDefaultIdentity(IMMDeviceEnumerator enumerator, DataFlow flow)
    {
        IMMDevice? device = null;
        nint pointer = nint.Zero;

        try
        {
            enumerator.GetDefaultAudioEndpoint(flow, MultimediaRole, out device);
            device.GetId(out pointer);
            string? identity = Marshal.PtrToStringUni(pointer);
            if (string.IsNullOrEmpty(identity))
                throw new InvalidOperationException("Windows did not return an audio endpoint identifier.");

            return identity;
        }
        finally
        {
            Marshal.FreeCoTaskMem(pointer);
            Release(device);
        }
    }

    private static void EnsureDefault(IMMDeviceEnumerator enumerator, DataFlow flow, string expected)
    {
        if (!string.Equals(GetDefaultIdentity(enumerator, flow), expected, StringComparison.Ordinal))
            throw new InvalidOperationException("The default audio device changed. Refresh the settings and try again.");
    }

    private static void Release(object? value)
    {
        if (value is not null)
            Marshal.ReleaseComObject(value);
    }

    [ComImport]
    [Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    private class MMDeviceEnumerator { }

    [ComImport]
    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceEnumerator
    {
        // Keep preceding slots in their native order.
        void EnumAudioEndpoints(DataFlow dataFlow, uint stateMask, out nint devices);
        void GetDefaultAudioEndpoint(DataFlow dataFlow, int role, out IMMDevice device);
        void GetDevice([MarshalAs(UnmanagedType.LPWStr)] string identity, out IMMDevice device);
    }

    [ComImport]
    [Guid("D666063F-1587-4E43-81F1-B948E807363F")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDevice
    {
        void Activate(in Guid interfaceId, uint classContext, nint activationParameters,
            [MarshalAs(UnmanagedType.Interface)] out IAudioEndpointVolume endpoint);
        void OpenPropertyStore(uint access, out nint properties);
        void GetId(out nint identity);
        void GetState(out uint state);
    }

    [ComImport]
    [Guid("5CDF2C82-841E-4546-9722-0CF74078229A")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioEndpointVolume
    {
        // Unused slots are declared to align the volume and mute calls with the native vtable.
        void RegisterControlChangeNotify(nint callback);
        void UnregisterControlChangeNotify(nint callback);
        void GetChannelCount(out uint channelCount);
        void SetMasterVolumeLevel(float decibels, nint eventContext);
        void SetMasterVolumeLevelScalar(float value, nint eventContext);
        void GetMasterVolumeLevel(out float decibels);
        void GetMasterVolumeLevelScalar(out float value);
        void SetChannelVolumeLevel(uint channel, float decibels, nint eventContext);
        void SetChannelVolumeLevelScalar(uint channel, float value, nint eventContext);
        void GetChannelVolumeLevel(uint channel, out float decibels);
        void GetChannelVolumeLevelScalar(uint channel, out float value);
        void SetMute([MarshalAs(UnmanagedType.Bool)] bool muted, nint eventContext);
        void GetMute([MarshalAs(UnmanagedType.Bool)] out bool muted);
    }
}
