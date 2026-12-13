using System;
using System.Runtime.InteropServices;

namespace MaterialSettings.Platform;

internal static class EndpointAudio
{
    internal enum DataFlow { Render, Capture }

    internal static int ReadLevel(DataFlow flow) => WithEndpoint(flow, endpoint =>
    {
        endpoint.GetMasterVolumeLevelScalar(out float value);
        if (!float.IsFinite(value) || value < 0f || value > 1f)
            throw new InvalidOperationException("The audio endpoint reported an invalid volume.");

        return (int)MathF.Round(value * 100f, MidpointRounding.AwayFromZero);
    });

    internal static void WriteLevel(DataFlow flow, int percent) =>
        WithEndpoint(flow, endpoint => endpoint.SetMasterVolumeLevelScalar(percent / 100f, nint.Zero));

    internal static int ReadMute(DataFlow flow) => WithEndpoint(flow, endpoint =>
    {
        endpoint.GetMute(out bool muted);
        return muted ? 1 : 0;
    });

    internal static void WriteMute(DataFlow flow, int muted) =>
        WithEndpoint(flow, endpoint => endpoint.SetMute(muted == 1, nint.Zero));

    private static void WithEndpoint(DataFlow flow, Action<IAudioEndpointVolume> operation) =>
        WithEndpoint(flow, endpoint =>
        {
            operation(endpoint);
            return 0;
        });

    private static T WithEndpoint<T>(DataFlow flow, Func<IAudioEndpointVolume, T> operation)
    {
        IMMDeviceEnumerator? enumerator = null;
        IMMDevice? device = null;
        IAudioEndpointVolume? volume = null;

        try
        {
            enumerator = (IMMDeviceEnumerator)new MMDeviceEnumerator();
            const int multimedia = 1; // ERole.eMultimedia
            const uint allClassContexts = 23; // CLSCTX_ALL
            enumerator.GetDefaultAudioEndpoint(flow, multimedia, out device);
            Guid interfaceId = typeof(IAudioEndpointVolume).GUID;
            device.Activate(in interfaceId, allClassContexts, nint.Zero, out volume);
            return operation(volume);
        }
        catch (COMException exception)
        {
            string direction = flow == DataFlow.Render ? "output" : "input";
            throw new InvalidOperationException(
                $"Could not access the default multimedia audio {direction} endpoint (0x{exception.HResult:X8}).",
                exception);
        }
        finally
        {
            // Each COM wrapper is local to this synchronous call and never escapes it.
            if (volume is not null)
                Marshal.ReleaseComObject(volume);
            if (device is not null)
                Marshal.ReleaseComObject(device);
            if (enumerator is not null)
                Marshal.ReleaseComObject(enumerator);
        }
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
    }

    [ComImport]
    [Guid("D666063F-1587-4E43-81F1-B948E807363F")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDevice
    {
        void Activate(in Guid interfaceId, uint classContext, nint activationParameters,
            [MarshalAs(UnmanagedType.Interface)] out IAudioEndpointVolume endpoint);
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
