using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class CollocationCatalogService : ICollocationCatalogService
{
    private readonly AppDbContext _db;
    public CollocationCatalogService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogCollocation>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default)
        => await _db.CatalogCollocations.Where(c => c.LanguageId == languageId).OrderBy(c => c.Phrase).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<CatalogCollocation> CreateAsync(CatalogCollocation item, CancellationToken cancellationToken = default)
    {
        await CatalogServiceHelper.EnsureLanguageExistsAsync(_db, item.LanguageId, cancellationToken);
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        _db.CatalogCollocations.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task UpdateAsync(CatalogCollocation item, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogCollocations.FindAsync([item.Id], cancellationToken) ?? throw new InvalidOperationException("Collocation not found.");
        existing.Phrase = item.Phrase; existing.Meaning = item.Meaning; existing.Example = item.Example;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogCollocations.FindAsync([id], cancellationToken) ?? throw new InvalidOperationException("Collocation not found.");
        _db.CatalogCollocations.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
