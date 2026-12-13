using DentalRes.Model.Configuration;

EnvironmentConfig.LoadEnvFile();

var builder = WebApplication.CreateBuilder(args);

// Configuration is read once at startup and shared as singletons.
builder.Services.AddSingleton(EnvironmentConfig.ReadDatabase());
builder.Services.AddSingleton(EnvironmentConfig.ReadJwt());
builder.Services.AddSingleton(EnvironmentConfig.ReadRabbitMq());
builder.Services.AddSingleton(EnvironmentConfig.ReadPayPal());

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
