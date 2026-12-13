using System.Diagnostics;
using System.Runtime.InteropServices;
using Windows.Devices.Enumeration;

namespace MaterialSettings.Devices;

internal sealed record AudioSession(string Endpoint, string Instance, int Percent, bool Muted);

internal static class AudioMixer
{
    internal static async Task<List<DeviceItem>> Read(Func<string,string,string> t)
    {
        var outputs = await DeviceInformation.FindAllAsync(DeviceClass.AudioRender);
        List<DeviceItem> items = [];
        bool incomplete = false;
        Visit(null, (endpoint, session) =>
        {
            session.GetState(out int state);
            if (state == 2) return false;
            var identity = (IPlaybackIdentity)session;
            var snapshot = Snapshot(endpoint, identity, (ISessionLevel)session);
            var name = Label(identity, session, t);
            var output = outputs.FirstOrDefault(d => d.Id.Contains(endpoint, StringComparison.OrdinalIgnoreCase))?.Name;
            string activity = state == 1 ? t("Playing", "播放中") : t("Idle", "閒置");
            string level = snapshot.Muted ? t("Muted", "已靜音") : t("Unmuted", "未靜音");
            items.Add(new(name, $"{activity} · {snapshot.Percent}% · {level}",
                output ?? t("Output name unavailable", "未能讀取輸出裝置名稱"), snapshot));
            return false;
        }, () => incomplete = true);
        if (incomplete)
            items.Add(new(t("Incomplete list", "清單未齊全"), t("An output or session was unavailable.", "未能讀取部分輸出或工作階段。"),
                t("Start playback and refresh the list.", "請開始播放，再重新整理清單。")));
        return items;
    }

    private static string Label(IPlaybackIdentity identity, IPlaybackSession session, Func<string,string,string> t)
    {
        if (identity.IsSystemSoundsSession() == 0) return t("System sounds", "系統音效");
        session.GetDisplayName(out string display);
        if (!string.IsNullOrWhiteSpace(display) && !display.StartsWith('@')) return display;
        identity.GetProcessId(out uint pid);
        if (pid > 0)
        {
            try
            {
                using var process = Process.GetProcessById((int)pid);
                return process.ProcessName;
            }
            catch (Exception) { /* The process can end between enumeration and lookup. */ }
        }
        return t("Audio session", "音訊工作階段");
    }

    private static AudioSession Snapshot(string endpoint, IPlaybackIdentity identity, ISessionLevel volume)
    {
        identity.GetSessionInstanceIdentifier(out string instance);
        volume.GetMasterVolume(out float scalar);
        volume.GetMute(out bool muted);
        if (string.IsNullOrEmpty(instance) || !float.IsFinite(scalar) || scalar is < 0 or > 1)
            throw new InvalidOperationException();
        return new(endpoint, instance, (int)MathF.Round(scalar * 100), muted);
    }

    internal static bool Change(AudioSession expected, int percent, bool mute)
    {
        if (percent is < 0 or > 100) return false;
        bool verified = false;
        Visit(expected.Endpoint, (endpoint, session) =>
        {
            var identity = (IPlaybackIdentity)session;
            identity.GetSessionInstanceIdentifier(out string instance);
            if (instance != expected.Instance) return false;
            var volume = (ISessionLevel)session;
            session.GetState(out int state);
            if (state == 2 || Snapshot(endpoint, identity, volume) != expected) return true;
            if (mute && !expected.Muted) volume.SetMute(true, 0);
            if (expected.Percent != percent) volume.SetMasterVolume(percent / 100f, 0);
            if (!mute && expected.Muted) volume.SetMute(false, 0);
            verified = Snapshot(endpoint, identity, volume) == (expected with { Percent = percent, Muted = mute });
            return true;
        }, () => { });
        return verified;
    }

    // Enumerate and release on a single worker thread. No COM object crosses an await.
    private static void Visit(string? target, Func<string,IPlaybackSession,bool> visit, Action unavailable)
    {
        var devices = (IAudioDevices)new AudioDevices();
        IAudioEndpoints? endpoints = null;
        try
        {
            devices.EnumAudioEndpoints(0, 1, out endpoints); // render, active
            endpoints.GetCount(out uint count);
            for (uint i = 0; i < count; i++)
            {
                IPlaybackEndpoint? endpoint = null;
                ISessionManager? manager = null;
                IPlaybackSessions? sessions = null;
                try
                {
                    endpoints.Item(i, out endpoint);
                    endpoint.GetId(out string id);
                    if (target != null && id != target) continue;
                    Guid iid = typeof(ISessionManager).GUID;
                    endpoint.Activate(in iid, 23, 0, out manager);
                    manager.GetSessionEnumerator(out sessions);
                    sessions.GetCount(out int size);
                    for (int j = 0; j < size; j++)
                    {
                        IPlaybackSession? session = null;
                        try
                        {
                            sessions.GetSession(j, out session);
                            if (visit(id, session)) return;
                        }
                        catch (Exception) when (target == null) { unavailable(); }
                        finally { if (session != null) Marshal.ReleaseComObject(session); }
                    }
                }
                catch (COMException) when (target == null) { unavailable(); }
                finally
                {
                    if (sessions != null) Marshal.ReleaseComObject(sessions);
                    if (manager != null) Marshal.ReleaseComObject(manager);
                    if (endpoint != null) Marshal.ReleaseComObject(endpoint);
                }
            }
        }
        finally
        {
            if (endpoints != null) Marshal.ReleaseComObject(endpoints);
            Marshal.ReleaseComObject(devices);
        }
    }
}
