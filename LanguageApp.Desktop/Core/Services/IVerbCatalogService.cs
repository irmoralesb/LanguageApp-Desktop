using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface IVerbCatalogService
{
    Task<IReadOnlyList<CatalogVerb>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<CatalogVerb?> GetWithConjugationsAsync(Guid verbId, CancellationToken cancellationToken = default);
    Task<CatalogVerb> CreateAsync(CatalogVerb verb, IReadOnlyList<CatalogVerbConjugation> conjugations, CancellationToken cancellationToken = default);
    Task UpdateAsync(CatalogVerb verb, IReadOnlyList<CatalogVerbConjugation> conjugations, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
