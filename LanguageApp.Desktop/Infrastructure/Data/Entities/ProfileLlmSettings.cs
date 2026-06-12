namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class ProfileLlmSettings
{
    public Guid ProfileId { get; set; }
    public string Provider { get; set; } = "openai";
    public string ApiBaseUrl { get; set; } = string.Empty;
    public byte[]? EncryptedApiKey { get; set; }
    public string Model { get; set; } = "gpt-4o";
    public int MaxTokens { get; set; } = 1024;
    public double Temperature { get; set; } = 0.7;
    public string? AdditionalSettingsJson { get; set; }

    public Profile Profile { get; set; } = null!;
}
