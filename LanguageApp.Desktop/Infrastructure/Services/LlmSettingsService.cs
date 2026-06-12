using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using LanguageApp.Desktop.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class LlmSettingsService : ILlmSettingsService
{
    private readonly AppDbContext _db;
    private readonly IApiKeyProtector _apiKeyProtector;

    public LlmSettingsService(AppDbContext db, IApiKeyProtector apiKeyProtector)
    {
        _db = db;
        _apiKeyProtector = apiKeyProtector;
    }

    public async Task<ProfileLlmSettings?> GetForProfileAsync(Guid profileId, CancellationToken cancellationToken = default)
    {
        return await _db.ProfileLlmSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.ProfileId == profileId, cancellationToken);
    }

    public async Task SaveAsync(Guid profileId, LlmSettingsInput input, CancellationToken cancellationToken = default)
    {
        var settings = await _db.ProfileLlmSettings
            .FirstOrDefaultAsync(s => s.ProfileId == profileId, cancellationToken);

        if (settings is null)
        {
            settings = new ProfileLlmSettings { ProfileId = profileId };
            _db.ProfileLlmSettings.Add(settings);
        }

        settings.Provider = input.Provider.Trim();
        settings.ApiBaseUrl = input.ApiBaseUrl.Trim();
        settings.Model = input.Model.Trim();
        settings.MaxTokens = input.MaxTokens;
        settings.Temperature = input.Temperature;
        settings.AdditionalSettingsJson = input.AdditionalSettingsJson;

        if (!string.IsNullOrWhiteSpace(input.ApiKey))
            settings.EncryptedApiKey = _apiKeyProtector.Protect(input.ApiKey.Trim());

        await _db.SaveChangesAsync(cancellationToken);
    }
}
