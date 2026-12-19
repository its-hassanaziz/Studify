namespace Studify.Common.Settings;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "Studify";
    public string Audience { get; set; } = "StudifyUsers";
    public int ExpiryMinutes { get; set; } = 120;
}
