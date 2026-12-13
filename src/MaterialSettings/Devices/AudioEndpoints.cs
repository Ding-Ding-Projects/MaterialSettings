using System.Runtime.InteropServices;

namespace MaterialSettings.Devices;

internal sealed record EndpointLevel(string Id, bool Input, float Scalar, bool Muted)
{
    internal int Percent => (int)MathF.Round(Scalar * 100, MidpointRounding.AwayFromZero);

    // Compare the raw reading before writing, even when the display rounds both levels alike.
    internal bool Matches(EndpointLevel expected, int percent, bool muted) =>
        Id == expected.Id && Input == expected.Input && Muted == muted &&
        (percent == expected.Percent ? Scalar == expected.Scalar : Percent == percent);
}

internal static class AudioEndpoints
{
    private const uint Active = 1, Disabled = 2, Unplugged = 8;

    internal static List<DeviceItem> Read(Func<string,string,string> t)
    {
        var devices = (IAudioDevices)new AudioDevices();
        List<DeviceItem> result = [];
        try
        {
            foreach (int flow in new[] { 0, 1 })
            {
                IAudioEndpoints? endpoints = null;
                try
                {
                    devices.EnumAudioEndpoints(flow, Active | Disabled | Unplugged, out endpoints);
                    string? main = DefaultId(devices, flow, 1);
                    string? calls = DefaultId(devices, flow, 2);
                    endpoints.GetCount(out uint count);
                    for (uint index = 0; index < count; index++)
                    {
                        IAudioDevice? device = null;
                        try
                        {
                            endpoints.Item(index, out device);
                            result.Add(Describe(device, flow == 1, main, calls, t));
                        }
                        catch (Exception)
                        {
                            result.Add(new(t("Device unavailable", "裝置無法使用"),
                                flow == 1 ? t("Input", "輸入") : t("Output", "輸出"),
                                t("Check the connection and refresh.", "請檢查連線再重新整理。")));
                        }
                        finally { if (device != null) Marshal.ReleaseComObject(device); }
                    }
                }
                catch (COMException)
                {
                    result.Add(new(flow == 1 ? t("Inputs", "輸入裝置") : t("Outputs", "輸出裝置"),
                        t("List unavailable", "未能讀取清單"), t("Refresh to try again.", "請重新整理再試。")));
                }
                finally { if (endpoints != null) Marshal.ReleaseComObject(endpoints); }
            }
            return result;
        }
        finally { Marshal.ReleaseComObject(devices); }
    }

    private static DeviceItem Describe(IAudioDevice device, bool input, string? main, string? calls,
        Func<string,string,string> t)
    {
        device.GetId(out string id);
        device.GetState(out uint state);
        var name = FriendlyName(device);
        var tags = new List<string> { input ? t("Input", "輸入") : t("Output", "輸出") };
        if (id == main) tags.Add(t("Default", "預設"));
        if (id == calls) tags.Add(t("Default for calls", "通話預設"));
        EndpointLevel? snapshot = null;
        if (state == Active && !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(id))
        {
            IDeviceLevel? level = null;
            try
            {
                level = device.Open<IDeviceLevel>();
                var first = ReadState(device, level);
                if (first.Id == id && first.Input == input && first == ReadState(device, level))
                    snapshot = first;
            }
            catch (Exception) { /* Keep the row visible without offering an unverified control. */ }
            finally { if (level != null) Marshal.ReleaseComObject(level); }
        }
        if (snapshot != null)
        {
            tags.Add($"{snapshot.Percent}%");
            tags.Add(snapshot.Muted ? t("Muted", "已靜音") : t("Unmuted", "未靜音"));
        }
        else tags.Add(state switch
        {
            Disabled => t("Disabled", "已停用"),
            Unplugged => t("Unplugged", "未插入"),
            _ => t("Controls unavailable", "未能使用控制項")
        });
        string detail = snapshot == null
            ? t("Check the device in Windows Settings and refresh.", "請喺 Windows 設定檢查裝置再重新整理。")
            : input ? t("Applies to all apps using this input. Unmuting can affect an active call.",
                "更改會影響所有使用呢個輸入嘅程式。取消靜音可能會影響進行中嘅通話。")
            : t("Applies to all sound on this output. Apply to confirm or refresh to discard.",
                "更改會影響呢個輸出嘅所有音效。按套用確認，或重新整理放棄更改。");
        return new(string.IsNullOrWhiteSpace(name) ? t("Unnamed audio device", "未命名音訊裝置") : name,
            string.Join(" · ", tags), detail, Endpoint: snapshot);
    }

    private static EndpointLevel ReadState(IAudioDevice device, IDeviceLevel level)
    {
        device.GetState(out uint state);
        device.GetId(out string id);
        ((IEndpointDirection)device).GetDataFlow(out int flow);
        if (state != Active || flow is not (0 or 1) || string.IsNullOrWhiteSpace(id))
            throw new InvalidOperationException();
        level.GetMasterVolumeLevelScalar(out float scalar);
        level.GetMute(out bool muted);
        if (!float.IsFinite(scalar) || scalar is < 0 or > 1) throw new InvalidOperationException();
        return new(id, flow == 1, scalar, muted);
    }

    internal static bool Change(EndpointLevel expected, int percent, bool muted)
    {
        if (percent is < 0 or > 100 || string.IsNullOrWhiteSpace(expected.Id)) return false;
        var devices = (IAudioDevices)new AudioDevices();
        IAudioDevice? device = null;
        IDeviceLevel? level = null;
        try
        {
            devices.GetDevice(expected.Id, out device);
            level = device.Open<IDeviceLevel>();
            if (ReadState(device, level) != expected) return false;

            // Mute first when requested. Unmute only after confirming the intended level.
            if (muted && !expected.Muted)
            {
                level.SetMute(true, 0);
                if (ReadState(device, level) != (expected with { Muted = true })) return false;
            }
            if (percent != expected.Percent)
            {
                level.SetMasterVolumeLevelScalar(percent / 100f, 0);
                if (!ReadState(device, level).Matches(expected, percent, muted || expected.Muted)) return false;
            }
            if (!muted && expected.Muted) level.SetMute(false, 0);
            return ReadState(device, level).Matches(expected, percent, muted);
        }
        finally
        {
            if (level != null) Marshal.ReleaseComObject(level);
            if (device != null) Marshal.ReleaseComObject(device);
            Marshal.ReleaseComObject(devices);
        }
    }

    private static string? DefaultId(IAudioDevices devices, int flow, int role)
    {
        IAudioDevice? device = null;
        try
        {
            devices.GetDefaultAudioEndpoint(flow, role, out device);
            device.GetId(out string id);
            return id;
        }
        catch (COMException) { return null; }
        finally { if (device != null) Marshal.ReleaseComObject(device); }
    }

    private static string? FriendlyName(IAudioDevice device)
    {
        var key = new AudioPropertyKey { Format = new("A45C254E-DF1C-4EFD-8020-67D146A850E0"), Id = 14 };
        IDeviceProperties? properties = null;
        AudioPropertyValue value = default;
        try
        {
            device.OpenPropertyStore(0, out properties);
            properties.GetValue(in key, out value);
            return value.Type == 31 ? Marshal.PtrToStringUni(value.Pointer) : null;
        }
        catch (COMException) { return null; }
        finally
        {
            PropVariantClear(ref value);
            if (properties != null) Marshal.ReleaseComObject(properties);
        }
    }

    [DllImport("ole32.dll")]
    private static extern int PropVariantClear(ref AudioPropertyValue value);
}
