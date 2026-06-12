using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface IAdverbCatalogService
{
    Task<IReadOnlyList<CatalogAdverb>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<CatalogAdverb> CreateAsync(CatalogAdverb item, CancellationToken cancellationToken = default);
    Task UpdateAsync(CatalogAdverb item, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
