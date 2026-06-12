using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class IdiomCatalogService : IIdiomCatalogService
{
    private readonly AppDbContext _db;
    public IdiomCatalogService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogIdiom>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default)
        => await _db.CatalogIdioms.Where(i => i.LanguageId == languageId).OrderBy(i => i.Text).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<CatalogIdiom> CreateAsync(CatalogIdiom item, CancellationToken cancellationToken = default)
    {
        await CatalogServiceHelper.EnsureLanguageExistsAsync(_db, item.LanguageId, cancellationToken);
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        _db.CatalogIdioms.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task UpdateAsync(CatalogIdiom item, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogIdioms.FindAsync([item.Id], cancellationToken) ?? throw new InvalidOperationException("Idiom not found.");
        existing.Text = item.Text; existing.Meaning = item.Meaning; existing.Example = item.Example;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogIdioms.FindAsync([id], cancellationToken) ?? throw new InvalidOperationException("Idiom not found.");
        _db.CatalogIdioms.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
