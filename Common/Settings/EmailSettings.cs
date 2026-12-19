namespace Studify.Common.Settings;

public class EmailSettings
{
    public const string SectionName = "Email";

    // When Host, UserName, Password, or FromEmail is empty, emails are written to the log (dev simulation mode).
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "Studify Scholarships";
    public string? ReplyToEmail { get; set; }

    // Base URL of the site, used to build links inside emails.
    public string AppBaseUrl { get; set; } = "https://localhost:7219";

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Host) &&
        !string.IsNullOrWhiteSpace(UserName) &&
        !string.IsNullOrWhiteSpace(Password) &&
        !string.IsNullOrWhiteSpace(FromEmail);
}
