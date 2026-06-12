using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class ContractionCatalogService : IContractionCatalogService
{
    private readonly AppDbContext _db;
    public ContractionCatalogService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogContraction>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default)
        => await _db.CatalogContractions.Where(c => c.LanguageId == languageId).OrderBy(c => c.Contraction).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<CatalogContraction> CreateAsync(CatalogContraction item, CancellationToken cancellationToken = default)
    {
        await CatalogServiceHelper.EnsureLanguageExistsAsync(_db, item.LanguageId, cancellationToken);
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        _db.CatalogContractions.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task UpdateAsync(CatalogContraction item, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogContractions.FindAsync([item.Id], cancellationToken) ?? throw new InvalidOperationException("Contraction not found.");
        existing.Contraction = item.Contraction; existing.FullForm = item.FullForm; existing.Example = item.Example;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogContractions.FindAsync([id], cancellationToken) ?? throw new InvalidOperationException("Contraction not found.");
        _db.CatalogContractions.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
