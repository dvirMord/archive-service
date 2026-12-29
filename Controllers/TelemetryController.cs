using ArchiveService.Configuration;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Controllers;

[ApiController]
[Route(Routes.Telemetry)]
public class TelemetryController : ControllerBase
{
    private readonly ITelemetryReader _reader;
    private readonly int _maxRangeMinutes;

    public TelemetryController(ITelemetryReader reader, IOptions<ArchiveOptions> options)
    {
        this._reader = reader;
        this._maxRangeMinutes = options.Value.MaxRangeMinutes;
    }

    [HttpGet]
    [ProducesResponseType<IEnumerable<TelemetryPacket>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public IActionResult Get(
        [FromQuery, BindRequired] string droneId,
        [FromQuery, BindRequired] DateTime from,
        [FromQuery, BindRequired] DateTime to,
        CancellationToken cancellationToken)
    {
        string? error = FindRangeError(from, to);
        if (error is not null)
            return Problem(error, statusCode: StatusCodes.Status400BadRequest);

        return Ok(this._reader.GetPackets(droneId, from, to, cancellationToken));
    }

    private string? FindRangeError(DateTime from, DateTime to)
    {
        if (from.Kind != DateTimeKind.Utc || to.Kind != DateTimeKind.Utc)
            return RequestMessages.TimeZoneMissing;
        if (from >= to)
            return RequestMessages.RangeReversed;
        if (to - from > TimeSpan.FromMinutes(this._maxRangeMinutes))
            return string.Format(RequestMessages.RangeTooLong, this._maxRangeMinutes);

        return null;
    }
}
