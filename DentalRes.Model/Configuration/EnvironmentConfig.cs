using System.Globalization;

namespace DentalRes.Model.Configuration;

/// <summary>
/// Single entry point for application configuration.
/// Values come from environment variables; locally they are loaded from the .env file
/// in the repository root, inside Docker they are provided by docker-compose (env_file).
/// Each Read* method is meant to be called once at startup and the result registered as a singleton.
/// </summary>
public static class EnvironmentConfig
{
    /// <summary>
    /// Loads the nearest .env file (searching parent directories) into environment variables.
    /// Variables that are already set (e.g. by docker-compose) are not overwritten.
    /// Does nothing when no .env file exists.
    /// </summary>
    public static void LoadEnvFile()
    {
        DotNetEnv.Env.NoClobber().TraversePath().Load();
    }

    public static DatabaseSettings ReadDatabase() =>
        new(GetRequired("CONNECTION_STRING"));

    public static JwtSettings ReadJwt() =>
        new(
            GetRequired("JWT_KEY"),
            GetRequired("JWT_ISSUER"),
            GetRequired("JWT_AUDIENCE"),
            GetRequiredInt("JWT_EXPIRATION_MINUTES"));

    public static CorsSettings ReadCors()
    {
        const string name = "CORS_ALLOWED_ORIGINS";
        var origins = GetRequired(name)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

        foreach (var origin in origins)
        {
            if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) || uri.AbsolutePath != "/" || origin.EndsWith('/'))
            {
                throw new InvalidOperationException(
                    $"Configuration value '{name}' contains '{origin}', which is not an origin like 'http://localhost:5000'.");
            }
        }

        return new CorsSettings(origins);
    }

    public static RabbitMqSettings ReadRabbitMq() =>
        new(
            GetRequired("RABBITMQ_HOST"),
            GetRequiredInt("RABBITMQ_PORT"),
            GetRequired("RABBITMQ_USERNAME"),
            GetRequired("RABBITMQ_PASSWORD"));

    public static SmtpSettings ReadSmtp() =>
        new(
            GetRequired("SMTP_HOST"),
            GetRequiredInt("SMTP_PORT"),
            GetRequiredBool("SMTP_USE_SSL"),
            GetRequired("SMTP_USERNAME"),
            GetRequired("SMTP_PASSWORD"),
            GetRequired("SMTP_SENDER_EMAIL"),
            GetRequired("SMTP_SENDER_NAME"));

    public static PayPalSettings ReadPayPal() =>
        new(
            GetRequired("PAYPAL_MODE"),
            GetRequired("PAYPAL_BASE_URL"),
            GetRequired("PAYPAL_CLIENT_ID"),
            GetRequired("PAYPAL_CLIENT_SECRET"),
            GetRequired("PAYPAL_CURRENCY"));

    private static string GetRequired(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Missing required configuration value '{name}'. Add it to the .env file.");
        }

        return value;
    }

    private static int GetRequiredInt(string name)
    {
        var value = GetRequired(name);
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
        {
            throw new InvalidOperationException(
                $"Configuration value '{name}' must be a whole number, but was '{value}'.");
        }

        return result;
    }

    private static bool GetRequiredBool(string name)
    {
        var value = GetRequired(name);
        if (!bool.TryParse(value, out var result))
        {
            throw new InvalidOperationException(
                $"Configuration value '{name}' must be 'true' or 'false', but was '{value}'.");
        }

        return result;
    }
}
