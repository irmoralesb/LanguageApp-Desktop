using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface IPrepositionCatalogService
{
    Task<IReadOnlyList<CatalogPreposition>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<CatalogPreposition> CreateAsync(CatalogPreposition item, CancellationToken cancellationToken = default);
    Task UpdateAsync(CatalogPreposition item, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
