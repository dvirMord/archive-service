using MongoDB.Driver;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class ConnectionCheck
{
    private readonly IMongoDatabase _database;
    private readonly ILogger<ConnectionCheck> _logger;

    public ConnectionCheck(IMongoDatabase database, ILogger<ConnectionCheck> logger)
    {
        this._database = database;
        this._logger = logger;
    }

    public async Task<bool> RunAsync()
    {
        string name = this._database.DatabaseNamespace.DatabaseName;

        try
        {
            // MongoDB accepts any database name, so a missing collection means a wrong name
            var collections = await this._database.ListCollectionNames().ToListAsync();
            if (!collections.Contains(Collections.TelemetryPackets))
            {
                this._logger.LogError(ConnectionMessages.MongoCollectionMissing, name, Collections.TelemetryPackets);
                return false;
            }

            this._logger.LogInformation(ConnectionMessages.MongoConnected, name);
            return true;
        }
        catch (Exception e) when (e is MongoException or TimeoutException)
        {
            // only the error type is logged, the full message may show the connection string
            this._logger.LogError(ConnectionMessages.MongoFailed, name, e.GetType().Name);
            return false;
        }
    }
}
