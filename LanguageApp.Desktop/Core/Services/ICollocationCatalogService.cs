using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface ICollocationCatalogService
{
    Task<IReadOnlyList<CatalogCollocation>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<CatalogCollocation> CreateAsync(CatalogCollocation item, CancellationToken cancellationToken = default);
    Task UpdateAsync(CatalogCollocation item, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
