using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class PrepositionCatalogService : IPrepositionCatalogService
{
    private readonly AppDbContext _db;
    public PrepositionCatalogService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogPreposition>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default)
        => await _db.CatalogPrepositions.Where(p => p.LanguageId == languageId).OrderBy(p => p.Word).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<CatalogPreposition> CreateAsync(CatalogPreposition item, CancellationToken cancellationToken = default)
    {
        await CatalogServiceHelper.EnsureLanguageExistsAsync(_db, item.LanguageId, cancellationToken);
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        _db.CatalogPrepositions.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task UpdateAsync(CatalogPreposition item, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogPrepositions.FindAsync([item.Id], cancellationToken) ?? throw new InvalidOperationException("Preposition not found.");
        existing.Word = item.Word; existing.Meaning = item.Meaning; existing.Example = item.Example;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogPrepositions.FindAsync([id], cancellationToken) ?? throw new InvalidOperationException("Preposition not found.");
        _db.CatalogPrepositions.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
