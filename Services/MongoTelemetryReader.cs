using System.Runtime.CompilerServices;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using MongoDB.Driver;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class MongoTelemetryReader : ITelemetryReader
{
    private static readonly ProjectionDefinition<TelemetryPacket, TelemetryPacket> NeededFields =
        Builders<TelemetryPacket>.Projection
            .Include(packet => packet.ArrivalUtc)
            .Include(packet => packet.KlvUtc)
            .Include(packet => packet.Telemetry);

    // without a size MongoDB sends up to 16 MB at once, which is more than a full hour
    private static readonly FindOptions SmallBatches = new() { BatchSize = ReadConfig.BatchSize };

    private readonly IMongoCollection<TelemetryPacket> _packets;

    public MongoTelemetryReader(IMongoDatabase database)
    {
        this._packets = database.GetCollection<TelemetryPacket>(Collections.TelemetryPackets);
    }

    public async IAsyncEnumerable<TelemetryPacket> GetPackets(
        string droneId, DateTime from, DateTime to, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var cursor = await this._packets
            .Find(packet => packet.DroneId == droneId && packet.ArrivalUtc >= from && packet.ArrivalUtc < to, SmallBatches)
            .SortBy(packet => packet.ArrivalUtc)
            .Project(NeededFields)
            .ToCursorAsync(cancellationToken);

        // only one batch is in memory at a time
        while (await cursor.MoveNextAsync(cancellationToken))
        {
            foreach (var packet in cursor.Current)
                yield return packet;
        }
    }
}
