using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class PhrasalVerbCatalogService : IPhrasalVerbCatalogService
{
    private readonly AppDbContext _db;
    public PhrasalVerbCatalogService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogPhrasalVerb>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default)
        => await _db.CatalogPhrasalVerbs.Where(p => p.LanguageId == languageId).OrderBy(p => p.Verb).ThenBy(p => p.Particle).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<CatalogPhrasalVerb> CreateAsync(CatalogPhrasalVerb item, CancellationToken cancellationToken = default)
    {
        await CatalogServiceHelper.EnsureLanguageExistsAsync(_db, item.LanguageId, cancellationToken);
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        _db.CatalogPhrasalVerbs.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task UpdateAsync(CatalogPhrasalVerb item, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogPhrasalVerbs.FindAsync([item.Id], cancellationToken) ?? throw new InvalidOperationException("Phrasal verb not found.");
        existing.Verb = item.Verb; existing.Particle = item.Particle; existing.Meaning = item.Meaning; existing.Example = item.Example;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogPhrasalVerbs.FindAsync([id], cancellationToken) ?? throw new InvalidOperationException("Phrasal verb not found.");
        _db.CatalogPhrasalVerbs.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
