using DentalRes.Model.Configuration;
using DentalRes.Worker;

EnvironmentConfig.LoadEnvFile();

var builder = Host.CreateApplicationBuilder(args);

// Configuration is read once at startup and shared as singletons.
builder.Services.AddSingleton(EnvironmentConfig.ReadRabbitMq());
builder.Services.AddSingleton(EnvironmentConfig.ReadSmtp());

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
