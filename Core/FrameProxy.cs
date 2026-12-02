namespace VideoConverter.Core;

/// <summary>A small H.264 file of the same colour decisions, so a player can run it.</summary>
/// <remarks>Seeking the original per frame costs seconds; a proxy is transcribed once and then
/// played, paused and stepped by the system player while the original keeps serving exact frames.</remarks>
public sealed class FrameProxy : IDisposable
{
    private readonly DirectoryInfo folder;
    public string Path { get; }
    public double Duration { get; }

    private FrameProxy(DirectoryInfo folder, string path, double duration)
    {
        this.folder = folder;
        Path = path;
        Duration = duration;
    }

    /// <summary>True when the source is already something a player accepts untouched.</summary>
    public static bool CanCopy(MediaInfo source, ImageExportOptions options)
        => options.SourceKind == "sdr"
           && source.Video.Text("codec_name") == "h264"
           && source.Video.Text("pix_fmt") is "yuv420p" or "yuvj420p";

    public static async Task<FrameProxy> CreateAsync(Transcoder engine, MediaTools tools, MediaInfo source,
        FrameTimeline timeline, ImageExportOptions options, int maximum, CancellationToken cancellation = default)
    {
        // Remuxing is nearly free, so an already-playable file never pays for a transcode.
        if (CanCopy(source, options))
        {
            try
            {
                return await RemuxAsync(tools, source, timeline, cancellation).ConfigureAwait(false);
            }
            catch (Exception) { }
        }

        // The same plan the stills use, minus the PNG at the end: one colour pipeline, two outputs.
        var plan = engine.Plan(tools, source, FrameExporter.RenderOptions(source, options, sdr: true), "preview.mkv",
            previewSize: maximum);
        int input = Array.IndexOf(plan.Arguments, "-i");
        var arguments = plan.Arguments.Take(input + 2).Skip(1).ToList();
        string filter = plan.Arguments[Array.IndexOf(plan.Arguments, "-vf") + 1];
        var folder = Directory.CreateTempSubdirectory("LumaRecode-proxy-");
        var file = System.IO.Path.Combine(folder.FullName, "proxy.mp4");
        arguments.InsertRange(0, ["-hide_banner", "-nostdin", "-n", "-y", "-threads:v", "4", "-filter_threads", "2"]);
        arguments.AddRange(["-map", "0:" + source.Video.Text("index"), "-map", "0:a:0?", "-sn", "-dn", "-map_metadata", "-1",
            "-vf", filter, "-fps_mode", "passthrough",
            "-c:v", "libx264", "-preset", "ultrafast", "-crf", "26", "-pix_fmt", "yuv420p", "-g", "48",
            "-c:a", "aac", "-b:a", "128k", "-ac", "2",
            "-movflags", "+faststart", file]);
        try
        {
            var result = await ProcessRunner.CaptureAsync(tools.Ffmpeg, arguments, cancellation,
                timeoutSeconds: 1800).ConfigureAwait(false);
            if (result.ExitCode != 0 || !File.Exists(file))
            {
                throw new InvalidDataException("预览代理生成失败：" + result.Error);
            }
            return new FrameProxy(folder, file, timeline.Duration);
        }
        catch
        {
            folder.Delete(recursive: true);
            throw;
        }
    }

    /// <summary>Copies the streams into MP4 without re-encoding the picture.</summary>
    private static async Task<FrameProxy> RemuxAsync(MediaTools tools, MediaInfo source, FrameTimeline timeline,
        CancellationToken cancellation)
    {
        var folder = Directory.CreateTempSubdirectory("LumaRecode-proxy-");
        var file = System.IO.Path.Combine(folder.FullName, "proxy.mp4");
        var arguments = new List<string>
        {
            "-hide_banner", "-nostdin", "-n", "-y", "-i", source.Path,
            "-map", "0:" + source.Video.Text("index"), "-map", "0:a:0?", "-sn", "-dn", "-map_metadata", "-1",
            "-c:v", "copy", "-c:a", "aac", "-b:a", "128k", "-ac", "2",
            "-movflags", "+faststart", file,
        };
        try
        {
            var result = await ProcessRunner.CaptureAsync(tools.Ffmpeg, arguments, cancellation,
                timeoutSeconds: 600).ConfigureAwait(false);
            if (result.ExitCode != 0 || !File.Exists(file))
            {
                throw new InvalidDataException(result.Error);
            }
            return new FrameProxy(folder, file, timeline.Duration);
        }
        catch
        {
            folder.Delete(recursive: true);
            throw;
        }
    }

    public void Dispose()
    {
        try
        {
            folder.Delete(recursive: true);
        }
        catch (IOException) { }
    }
}
