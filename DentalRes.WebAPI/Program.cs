using DentalRes.Model.Configuration;
using DentalRes.Services.Database;

EnvironmentConfig.LoadEnvFile();

var builder = WebApplication.CreateBuilder(args);

// Configuration is read once at startup and shared as singletons.
builder.Services.AddSingleton(EnvironmentConfig.ReadDatabase());
builder.Services.AddSingleton(EnvironmentConfig.ReadJwt());
builder.Services.AddSingleton(EnvironmentConfig.ReadRabbitMq());
builder.Services.AddSingleton(EnvironmentConfig.ReadPayPal());

builder.Services.AddDentalResDatabase();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
