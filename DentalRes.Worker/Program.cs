using DentalRes.Model.Configuration;
using DentalRes.Worker.Consumers;

EnvironmentConfig.LoadEnvFile();

var builder = Host.CreateApplicationBuilder(args);

// UTC timestamps make log entries comparable across containers.
builder.Logging.AddSimpleConsole(options =>
{
    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff 'UTC' ";
    options.UseUtcTimestamp = true;
});

// Configuration is read once at startup and shared as singletons.
builder.Services.AddSingleton(EnvironmentConfig.ReadRabbitMq());
builder.Services.AddSingleton(EnvironmentConfig.ReadSmtp());

builder.Services.AddHostedService<EmailQueueConsumer>();

var host = builder.Build();
await host.RunAsync();
