using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class VerbCatalogService : IVerbCatalogService
{
    private readonly AppDbContext _db;

    public VerbCatalogService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogVerb>> GetByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default)
    {
        return await _db.CatalogVerbs
            .Where(v => v.LanguageId == languageId)
            .OrderBy(v => v.Infinitive)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<CatalogVerb?> GetWithConjugationsAsync(Guid verbId, CancellationToken cancellationToken = default)
    {
        return await _db.CatalogVerbs
            .Include(v => v.Conjugations)
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == verbId, cancellationToken);
    }

    public async Task<CatalogVerb> CreateAsync(CatalogVerb verb, IReadOnlyList<CatalogVerbConjugation> conjugations, CancellationToken cancellationToken = default)
    {
        await CatalogServiceHelper.EnsureLanguageExistsAsync(_db, verb.LanguageId, cancellationToken);
        verb.Id = verb.Id == Guid.Empty ? Guid.NewGuid() : verb.Id;
        foreach (var c in conjugations)
        {
            c.Id = c.Id == Guid.Empty ? Guid.NewGuid() : c.Id;
            c.VerbId = verb.Id;
            verb.Conjugations.Add(c);
        }

        _db.CatalogVerbs.Add(verb);
        await _db.SaveChangesAsync(cancellationToken);
        return verb;
    }

    public async Task UpdateAsync(CatalogVerb verb, IReadOnlyList<CatalogVerbConjugation> conjugations, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogVerbs
            .Include(v => v.Conjugations)
            .FirstOrDefaultAsync(v => v.Id == verb.Id, cancellationToken)
            ?? throw new InvalidOperationException("Verb not found.");

        existing.Infinitive = verb.Infinitive;
        existing.Translation = verb.Translation;
        existing.Notes = verb.Notes;

        _db.CatalogVerbConjugations.RemoveRange(existing.Conjugations);
        foreach (var c in conjugations)
        {
            c.Id = c.Id == Guid.Empty ? Guid.NewGuid() : c.Id;
            c.VerbId = existing.Id;
            _db.CatalogVerbConjugations.Add(c);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogVerbs.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException("Verb not found.");
        _db.CatalogVerbs.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
