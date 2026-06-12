using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface IIdiomCatalogService
{
    Task<IReadOnlyList<CatalogIdiom>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<CatalogIdiom> CreateAsync(CatalogIdiom item, CancellationToken cancellationToken = default);
    Task UpdateAsync(CatalogIdiom item, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
