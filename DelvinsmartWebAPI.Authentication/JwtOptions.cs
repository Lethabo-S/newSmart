using System;
using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;

namespace DelvinsmartWebAPI.Authentication;

public sealed class JwtOptions
{
    public string SigningKey { get; init; } = string.Empty;

    public string Issuer { get; init; } = "DelvinsmartAPI";

    public string Audience { get; init; } = "Delvinsmart";

    public int AccessTokenMinutes { get; init; } = 15;

    public static JwtOptions FromConfiguration(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        string signingKey = configuration["Jwt:SigningKey"]?.Trim() ?? string.Empty;

        // Local development may run without a launch profile or User Secrets.
        // Generate a process-local key so development can start without ever
        // allowing a missing key in staging or production.
        string environment = configuration["DOTNET_ENVIRONMENT"]?.Trim()
            ?? configuration["ASPNETCORE_ENVIRONMENT"]?.Trim()
            ?? string.Empty;

        if (string.IsNullOrWhiteSpace(signingKey)
            && string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase))
        {
            signingKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        }

        if (string.IsNullOrWhiteSpace(signingKey) || signingKey.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:SigningKey is missing or invalid. Configure a secret containing at least 32 characters " +
                "using User Secrets, an environment variable named Jwt__SigningKey, or secure deployment configuration.");
        }

        int accessTokenMinutes = configuration.GetValue("Jwt:AccessTokenMinutes", 15);
        if (accessTokenMinutes is < 5 or > 60)
        {
            throw new InvalidOperationException("Jwt:AccessTokenMinutes must be between 5 and 60 minutes.");
        }

        string issuer = configuration["Jwt:Issuer"]?.Trim() ?? "DelvinsmartAPI";
        string audience = configuration["Jwt:Audience"]?.Trim() ?? "Delvinsmart";

        if (string.IsNullOrWhiteSpace(issuer))
        {
            throw new InvalidOperationException("Jwt:Issuer must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(audience))
        {
            throw new InvalidOperationException("Jwt:Audience must not be empty.");
        }

        return new JwtOptions
        {
            SigningKey = signingKey,
            Issuer = issuer,
            Audience = audience,
            AccessTokenMinutes = accessTokenMinutes
        };
    }
}
