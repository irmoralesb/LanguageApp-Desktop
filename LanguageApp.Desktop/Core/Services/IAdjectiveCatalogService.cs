using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface IAdjectiveCatalogService
{
    Task<IReadOnlyList<CatalogAdjective>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<CatalogAdjective> CreateAsync(CatalogAdjective item, CancellationToken cancellationToken = default);
    Task UpdateAsync(CatalogAdjective item, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
