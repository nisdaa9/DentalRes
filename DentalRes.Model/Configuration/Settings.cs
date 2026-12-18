namespace DentalRes.Model.Configuration;

public sealed record DatabaseSettings(string ConnectionString);

public sealed record JwtSettings(string Key, string Issuer, string Audience, int ExpirationMinutes);

public sealed record CorsSettings(IReadOnlyList<string> AllowedOrigins);

public sealed record RabbitMqSettings(string Host, int Port, string Username, string Password);

public sealed record SmtpSettings(
    string Host,
    int Port,
    bool UseSsl,
    string Username,
    string Password,
    string SenderEmail,
    string SenderName);

public sealed record PayPalSettings(
    string Mode,
    string BaseUrl,
    string ClientId,
    string ClientSecret,
    string Currency);
