using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class ProfileDictionaryService : IProfileDictionaryService
{
    private readonly AppDbContext _db;

    public ProfileDictionaryService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<ProfileDictionaryWord>> GetByProfileAndLanguageAsync(Guid profileId, Guid languageId, CancellationToken cancellationToken = default)
    {
        return await _db.ProfileDictionaryWords
            .Where(w => w.ProfileId == profileId && w.LanguageId == languageId)
            .OrderBy(w => w.Word)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<ProfileDictionaryWord> CreateAsync(ProfileDictionaryWord word, CancellationToken cancellationToken = default)
    {
        if (!await _db.Profiles.AnyAsync(p => p.Id == word.ProfileId, cancellationToken))
            throw new InvalidOperationException("Profile not found.");
        await CatalogServiceHelper.EnsureLanguageExistsAsync(_db, word.LanguageId, cancellationToken);

        word.Id = word.Id == Guid.Empty ? Guid.NewGuid() : word.Id;
        word.CreatedAt = word.CreatedAt == default ? DateTime.UtcNow : word.CreatedAt;
        _db.ProfileDictionaryWords.Add(word);
        await _db.SaveChangesAsync(cancellationToken);
        return word;
    }

    public async Task UpdateAsync(ProfileDictionaryWord word, CancellationToken cancellationToken = default)
    {
        var existing = await _db.ProfileDictionaryWords.FindAsync([word.Id], cancellationToken)
            ?? throw new InvalidOperationException("Dictionary word not found.");
        existing.Word = word.Word;
        existing.Notes = word.Notes;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.ProfileDictionaryWords.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException("Dictionary word not found.");
        _db.ProfileDictionaryWords.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
