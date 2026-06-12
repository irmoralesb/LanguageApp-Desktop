using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class SayingCatalogService : ISayingCatalogService
{
    private readonly AppDbContext _db;
    public SayingCatalogService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogSaying>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default)
        => await _db.CatalogSayings.Where(s => s.LanguageId == languageId).OrderBy(s => s.Text).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<CatalogSaying> CreateAsync(CatalogSaying item, CancellationToken cancellationToken = default)
    {
        await CatalogServiceHelper.EnsureLanguageExistsAsync(_db, item.LanguageId, cancellationToken);
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        _db.CatalogSayings.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task UpdateAsync(CatalogSaying item, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogSayings.FindAsync([item.Id], cancellationToken) ?? throw new InvalidOperationException("Saying not found.");
        existing.Text = item.Text; existing.Meaning = item.Meaning;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogSayings.FindAsync([id], cancellationToken) ?? throw new InvalidOperationException("Saying not found.");
        _db.CatalogSayings.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
