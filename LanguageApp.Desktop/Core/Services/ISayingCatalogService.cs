using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface ISayingCatalogService
{
    Task<IReadOnlyList<CatalogSaying>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<CatalogSaying> CreateAsync(CatalogSaying item, CancellationToken cancellationToken = default);
    Task UpdateAsync(CatalogSaying item, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
