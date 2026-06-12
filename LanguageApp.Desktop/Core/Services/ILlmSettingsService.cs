using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface ILlmSettingsService
{
    Task<ProfileLlmSettings?> GetForProfileAsync(Guid profileId, CancellationToken cancellationToken = default);
    Task SaveAsync(Guid profileId, LlmSettingsInput input, CancellationToken cancellationToken = default);
}

public sealed record LlmSettingsInput(
    string Provider,
    string ApiBaseUrl,
    string? ApiKey,
    string Model,
    int MaxTokens,
    double Temperature,
    string? AdditionalSettingsJson);
