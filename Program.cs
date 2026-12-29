using ArchiveService.Configuration;
using ArchiveService.Interfaces;
using ArchiveService.Services;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using static ArchiveService.Constants.Constants;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<MongoOptions>()
    .BindConfiguration(MongoOptions.SectionName)
    .Validate(options => options.IsComplete(), SettingsMessages.MongoSettingsMissing)
    .ValidateOnStart();
builder.Services.AddOptions<ArchiveOptions>()
    .BindConfiguration(ArchiveOptions.SectionName)
    .Validate(options => options.IsComplete(), SettingsMessages.ArchiveSettingsMissing)
    .ValidateOnStart();
builder.Services.AddSingleton<ConnectionCheck>();
builder.Services.AddSingleton(OpenDatabase);
builder.Services.AddSingleton<ITelemetryReader, MongoTelemetryReader>();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

await using var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();

try
{
    app.Services.GetRequiredService<IStartupValidator>().Validate();

    var connectionCheck = app.Services.GetRequiredService<ConnectionCheck>();
    if (!await connectionCheck.RunAsync())
        return ExitCodes.StartupFailed;
}
catch (OptionsValidationException e)
{
    app.Logger.LogCritical(SettingsMessages.InvalidSettings, e.Message);
    return ExitCodes.StartupFailed;
}
catch (MongoConfigurationException e)
{
    // only the error type is logged, the full message may show the connection string
    app.Logger.LogCritical(SettingsMessages.InvalidSettings, e.GetType().Name);
    return ExitCodes.StartupFailed;
}

await app.RunAsync();
return ExitCodes.Success;

// one connection for the whole service
static IMongoDatabase OpenDatabase(IServiceProvider services)
{
    var options = services.GetRequiredService<IOptions<MongoOptions>>().Value;
    var settings = MongoClientSettings.FromConnectionString(options.ConnectionString);
    settings.ServerSelectionTimeout = TimeSpan.FromSeconds(ConnectionCheckConfig.TimeoutSeconds);
    return new MongoClient(settings).GetDatabase(options.Database);
}
