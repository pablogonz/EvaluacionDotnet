namespace UserApi.Settings;

public sealed class ValidationSettings
{
    public const string SectionName = "ValidationRules";

    public string EmailRegex { get; set; } = string.Empty;
    public string PasswordRegex { get; set; } = string.Empty;
}
