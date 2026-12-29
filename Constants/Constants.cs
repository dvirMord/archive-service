namespace ArchiveService.Constants;

public static class Constants
{
    public static class ExitCodes
    {
        public const int Success = 0;
        public const int StartupFailed = 1;
    }

    public static class ConnectionCheckConfig
    {
        public const int TimeoutSeconds = 5;
    }

    public static class ReadConfig
    {
        public const int BatchSize = 1000;
    }

    public static class Collections
    {
        public const string TelemetryPackets = "telemetry_packets";
    }

    public static class Routes
    {
        public const string Telemetry = "api/archive/v1/telemetry";
    }

    public static class SettingsMessages
    {
        public const string MongoSettingsMissing = "Mongo settings are missing: ConnectionString and Database are required.";
        public const string ArchiveSettingsMissing = "Archive settings are missing: MaxRangeMinutes must be above zero.";
        public const string InvalidSettings = "Service stopped, invalid settings: {Reason}";
    }

    public static class ConnectionMessages
    {
        public const string MongoConnected = "MongoDB connected: database {Database}.";
        public const string MongoFailed = "MongoDB connection failed, database {Database}: {Error}";
        public const string MongoCollectionMissing = "MongoDB database {Database} has no {Collection} collection. Check the name, or run create-indexes.js.";
    }

    public static class RequestMessages
    {
        public const string TimeZoneMissing = "from and to must include a time zone, for example 2026-12-29T10:00:00Z.";
        public const string RangeReversed = "from must be earlier than to.";
        public const string RangeTooLong = "The range is too long, the maximum is {0} minutes. Ask for several ranges one after the other.";
    }
}
