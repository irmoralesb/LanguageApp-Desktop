using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class AdverbCatalogService : IAdverbCatalogService
{
    private readonly AppDbContext _db;
    public AdverbCatalogService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogAdverb>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default)
        => await _db.CatalogAdverbs.Where(a => a.LanguageId == languageId).OrderBy(a => a.Word).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<CatalogAdverb> CreateAsync(CatalogAdverb item, CancellationToken cancellationToken = default)
    {
        await CatalogServiceHelper.EnsureLanguageExistsAsync(_db, item.LanguageId, cancellationToken);
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        _db.CatalogAdverbs.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task UpdateAsync(CatalogAdverb item, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogAdverbs.FindAsync([item.Id], cancellationToken) ?? throw new InvalidOperationException("Adverb not found.");
        existing.Word = item.Word; existing.Translation = item.Translation; existing.Category = item.Category;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogAdverbs.FindAsync([id], cancellationToken) ?? throw new InvalidOperationException("Adverb not found.");
        _db.CatalogAdverbs.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
