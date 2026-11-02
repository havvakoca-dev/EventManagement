namespace EventManagement.Services.Settings;

// Strongly typed view of the "Jwt" configuration section.
// Key comes from User Secrets (or an environment variable in production);
// Issuer and Audience come from appsettings.json.
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiresMinutes { get; set; } = 60;
}