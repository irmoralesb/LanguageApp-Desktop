using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface INounCatalogService
{
    Task<IReadOnlyList<CatalogNoun>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<CatalogNoun> CreateAsync(CatalogNoun noun, CancellationToken cancellationToken = default);
    Task UpdateAsync(CatalogNoun noun, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
