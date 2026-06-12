using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class NounCatalogService : INounCatalogService
{
    private readonly AppDbContext _db;

    public NounCatalogService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogNoun>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default)
    {
        return await _db.CatalogNouns
            .Where(n => n.LanguageId == languageId)
            .OrderBy(n => n.Word)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<CatalogNoun> CreateAsync(CatalogNoun noun, CancellationToken cancellationToken = default)
    {
        await CatalogServiceHelper.EnsureLanguageExistsAsync(_db, noun.LanguageId, cancellationToken);
        noun.Id = noun.Id == Guid.Empty ? Guid.NewGuid() : noun.Id;
        _db.CatalogNouns.Add(noun);
        await _db.SaveChangesAsync(cancellationToken);
        return noun;
    }

    public async Task UpdateAsync(CatalogNoun noun, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogNouns.FindAsync([noun.Id], cancellationToken)
            ?? throw new InvalidOperationException("Noun not found.");
        existing.Word = noun.Word;
        existing.PluralForm = noun.PluralForm;
        existing.Translation = noun.Translation;
        existing.FrequencyRank = noun.FrequencyRank;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogNouns.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException("Noun not found.");
        _db.CatalogNouns.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
