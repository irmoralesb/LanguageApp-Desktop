using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class AdjectiveCatalogService : IAdjectiveCatalogService
{
    private readonly AppDbContext _db;
    public AdjectiveCatalogService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogAdjective>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default)
        => await _db.CatalogAdjectives.Where(a => a.LanguageId == languageId).OrderBy(a => a.Word).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<CatalogAdjective> CreateAsync(CatalogAdjective item, CancellationToken cancellationToken = default)
    {
        await CatalogServiceHelper.EnsureLanguageExistsAsync(_db, item.LanguageId, cancellationToken);
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        _db.CatalogAdjectives.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task UpdateAsync(CatalogAdjective item, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogAdjectives.FindAsync([item.Id], cancellationToken) ?? throw new InvalidOperationException("Adjective not found.");
        existing.Word = item.Word; existing.ComparativeForm = item.ComparativeForm; existing.SuperlativeForm = item.SuperlativeForm; existing.Translation = item.Translation;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogAdjectives.FindAsync([id], cancellationToken) ?? throw new InvalidOperationException("Adjective not found.");
        _db.CatalogAdjectives.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
