using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface IPhrasalVerbCatalogService
{
    Task<IReadOnlyList<CatalogPhrasalVerb>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<CatalogPhrasalVerb> CreateAsync(CatalogPhrasalVerb item, CancellationToken cancellationToken = default);
    Task UpdateAsync(CatalogPhrasalVerb item, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
