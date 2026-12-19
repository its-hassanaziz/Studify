namespace Studify.Common.Settings;

public class FirebaseSettings
{
    public const string SectionName = "Firebase";

    public string ApiKey { get; set; } = string.Empty;
    public string AuthDomain { get; set; } = string.Empty;
    public string ProjectId { get; set; } = string.Empty;
    public string AppId { get; set; } = string.Empty;
    public string ServiceAccountKeyPath { get; set; } = string.Empty;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ApiKey) &&
        !string.IsNullOrWhiteSpace(AuthDomain) &&
        !string.IsNullOrWhiteSpace(ProjectId) &&
        !string.IsNullOrWhiteSpace(AppId);
}
