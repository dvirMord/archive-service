using ArchiveService.DTOs;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using ArchiveService.ROs;
using Microsoft.AspNetCore.Mvc;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Controllers;

[ApiController]
[Route(ArchiveApi.Route)]
public class RecordingsController : ControllerBase
{
    private readonly IRecordingScanner _recordingScanner;
    private readonly IRecordingsDatabase _recordingsDatabase;

    public RecordingsController(IRecordingScanner recordingScanner, IRecordingsDatabase recordingsDatabase)
    {
        this._recordingScanner = recordingScanner;
        this._recordingsDatabase = recordingsDatabase;
    }

    [HttpGet(ArchiveApi.RecordingsEndpoint)]
    public async Task<IActionResult> GetRecordings([FromQuery] RecordingsRequestDto request, CancellationToken ct)
    {
        List<Recording> recordings = await this._recordingsDatabase.FindAsync(request.DroneId, request.From, request.To, ct);
        return Ok(recordings.Select(recording => new RecordingRo
        {
            StartUtc = recording.StartUtc,
            EndUtc = recording.EndUtc,
            StartIsExact = recording.StartIsExact,
            VideoUrl = string.Format(ArchiveApi.RecordingVideoUrl, recording.FileName)
        }));
    }

    // Wowza calls this when a recording file is finished
    [HttpPost(ArchiveApi.RecordingsWebhookEndpoint)]
    public async Task<IActionResult> RecordingFinished()
    {
        await this._recordingScanner.ScanAsync();
        return Ok();
    }
}
