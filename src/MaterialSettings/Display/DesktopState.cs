using System.Runtime.InteropServices;

namespace MaterialSettings.Display;

internal static partial class DesktopWallpaper
{
    internal sealed record Output(string Id, string Picture);

    internal sealed record DesktopState(int Fit, uint Background, Album Album, Output[] Outputs)
    {
        internal bool CanEdit => Fit is >= 0 and <= 5 && Album.Identifiable &&
            Outputs.Length > 0 && Outputs.All(o => !string.IsNullOrWhiteSpace(o.Id)) &&
            Outputs.Select(o => o.Id).Distinct(StringComparer.Ordinal).Count() == Outputs.Length;

        internal string? SharedPicture => CanEdit && !Album.IsSlideshow &&
            Outputs.All(o => o.Picture == Outputs[0].Picture) ? Outputs[0].Picture : null;

        internal bool SameDisplays(DesktopState other) =>
            CanEdit && other.CanEdit && Outputs.Length == other.Outputs.Length &&
            Outputs.All(o => other.Outputs.Any(candidate => candidate.Id == o.Id));

        internal bool MatchesDraft(DesktopState other) =>
            SameDisplays(other) && Fit == other.Fit && Background == other.Background &&
            Album.Matches(other.Album) && Outputs.All(o => other.Outputs.Contains(o));

        internal bool ConfirmsPicture(DesktopState actual, string path, int position) =>
            SameDisplays(actual) && actual.Fit == position && actual.Album.Status == 1 &&
            !string.IsNullOrEmpty(path) && actual.Outputs.All(o => o.Picture == path);

        internal bool CanAdvance(DesktopState actual, string id) =>
            SameDisplays(actual) && Album.Running && Album.Matches(actual.Album) &&
            actual.Outputs.Any(o => o.Id == id);
    }

    private static DesktopState ReadState(IWallpaper api)
    {
        api.GetPosition(out int fit);
        api.GetBackgroundColor(out uint background);
        api.GetMonitorDevicePathCount(out uint count);
        if (count > 128) throw new InvalidOperationException();
        var outputs = new List<Output>();
        for (uint i = 0; i < count; ++i)
        {
            api.GetMonitorDevicePathAt(i, out var id);
            if (string.IsNullOrWhiteSpace(id)) throw new InvalidOperationException();
            int result = api.GetMonitorRECT(id, out var bounds);
            if (result == 1) continue; // S_FALSE identifies a remembered but disconnected monitor.
            Marshal.ThrowExceptionForHR(result);
            if (result != 0 || bounds.Right <= bounds.Left || bounds.Bottom <= bounds.Top ||
                api.GetWallpaper(id, out var picture) != 0 || picture == null)
                throw new InvalidOperationException();
            outputs.Add(new Output(id, picture));
        }
        return new DesktopState(fit, background, ReadAlbum(api), outputs.ToArray());
    }

    internal static DesktopState Read() => Use(ReadState);
}
