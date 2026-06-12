using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface ILanguageCatalogService
{
    Task<IReadOnlyList<Language>> GetCatalogAsync(CancellationToken cancellationToken = default);
    Task SetLanguageEnabledAsync(Guid languageId, bool isEnabled, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Language>> GetProfileLanguagesAsync(Guid profileId, CancellationToken cancellationToken = default);
    Task SetProfileLanguagesAsync(Guid profileId, IReadOnlyList<Guid> languageIds, CancellationToken cancellationToken = default);
}
