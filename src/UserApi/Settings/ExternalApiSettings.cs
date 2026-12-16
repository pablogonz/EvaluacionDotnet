namespace UserApi.Settings;

public sealed class ExternalApiSettings
{
    public const string SectionName = "ExternalApis";

    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
}
