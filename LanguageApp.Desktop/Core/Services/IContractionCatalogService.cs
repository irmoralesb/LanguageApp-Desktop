using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface IContractionCatalogService
{
    Task<IReadOnlyList<CatalogContraction>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<CatalogContraction> CreateAsync(CatalogContraction item, CancellationToken cancellationToken = default);
    Task UpdateAsync(CatalogContraction item, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
