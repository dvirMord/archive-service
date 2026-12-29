using System.Globalization;
using System.Text.Json;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class RecordingFileReader : IRecordingFileReader
{
    public async Task<Recording> ReadAsync(string filePath)
    {
        string fileName = Path.GetFileName(filePath);

        // ffprobe comes with FFmpeg and prints the details of a video file as JSON
        string json = await CommandRunner.RunAsync(Ffprobe.Command, [.. Ffprobe.Arguments, filePath]);

        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement format = document.RootElement.GetProperty(Ffprobe.FormatField);
        DateTime startUtc = format.GetProperty(Ffprobe.TagsField).GetProperty(Ffprobe.CreationTimeField).GetDateTime();
        double durationSeconds = double.Parse(format.GetProperty(Ffprobe.DurationField).GetString()!, CultureInfo.InvariantCulture);

        return new Recording
        {
            DroneId = fileName.Split(RecordingFiles.DroneIdSeparator)[0],
            FileName = fileName,
            StartUtc = startUtc,
            EndUtc = startUtc.AddSeconds(durationSeconds),
            StartIsExact = false
        };
    }
}
