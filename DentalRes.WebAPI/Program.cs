using DentalRes.Model.Configuration;
using DentalRes.Services;
using DentalRes.Services.Database;
using DentalRes.Services.Mapping;
using DentalRes.WebAPI.Extensions;
using DentalRes.WebAPI.Middleware;

EnvironmentConfig.LoadEnvFile();

var builder = WebApplication.CreateBuilder(args);

// UTC timestamps make log entries comparable across containers.
builder.Logging.AddSimpleConsole(options =>
{
    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff 'UTC' ";
    options.UseUtcTimestamp = true;
});

// Configuration is read once at startup and shared as singletons.
var jwtSettings = EnvironmentConfig.ReadJwt();
builder.Services.AddSingleton(EnvironmentConfig.ReadDatabase());
builder.Services.AddSingleton(jwtSettings);
builder.Services.AddSingleton(EnvironmentConfig.ReadRabbitMq());
builder.Services.AddSingleton(EnvironmentConfig.ReadPayPal());

builder.Services.AddDentalResDatabase();
builder.Services.AddDentalResMapping();
builder.Services.AddDentalResServices();

builder.Services.AddJwtAuthentication(jwtSettings);
builder.Services.AddAuthorization();
builder.Services.AddDentalResCors(EnvironmentConfig.ReadCors());

builder.Services.AddControllers();
builder.Services.AddSwaggerWithJwt();

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();

// Must be first so it catches exceptions from every middleware and controller after it.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger only documents the API; every protected endpoint still requires a valid token.
app.UseSwagger();
app.UseSwaggerUI(options => options.DocumentTitle = "DentalRes API");

app.UseCors(CorsExtensions.PolicyName);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
