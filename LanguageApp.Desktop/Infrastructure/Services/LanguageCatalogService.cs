using LanguageApp.Desktop.Core.Events;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class LanguageCatalogService : ILanguageCatalogService
{
    private readonly AppDbContext _db;
    private readonly IMediator _mediator;

    public LanguageCatalogService(AppDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    public async Task<IReadOnlyList<Language>> GetCatalogAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Languages
            .OrderBy(l => l.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task SetLanguageEnabledAsync(Guid languageId, bool isEnabled, CancellationToken cancellationToken = default)
    {
        var language = await _db.Languages.FindAsync([languageId], cancellationToken)
            ?? throw new InvalidOperationException("Language not found.");

        language.IsEnabled = isEnabled;
        await _db.SaveChangesAsync(cancellationToken);
        await _mediator.Publish(new LanguageCatalogChangedEvent(), cancellationToken);
    }

    public async Task<IReadOnlyList<Language>> GetProfileLanguagesAsync(Guid profileId, CancellationToken cancellationToken = default)
    {
        return await _db.ProfileLanguages
            .Where(pl => pl.ProfileId == profileId)
            .Select(pl => pl.Language)
            .OrderBy(l => l.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task SetProfileLanguagesAsync(Guid profileId, IReadOnlyList<Guid> languageIds, CancellationToken cancellationToken = default)
    {
        if (languageIds.Count == 0)
            throw new InvalidOperationException("At least one language must be selected.");

        var enabledIds = await _db.Languages
            .Where(l => l.IsEnabled && languageIds.Contains(l.Id))
            .Select(l => l.Id)
            .ToListAsync(cancellationToken);

        if (enabledIds.Count == 0)
            throw new InvalidOperationException("At least one enabled language must be selected.");

        var existing = await _db.ProfileLanguages
            .Where(pl => pl.ProfileId == profileId)
            .ToListAsync(cancellationToken);

        _db.ProfileLanguages.RemoveRange(existing);

        foreach (var languageId in enabledIds)
        {
            _db.ProfileLanguages.Add(new ProfileLanguage
            {
                ProfileId = profileId,
                LanguageId = languageId
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
        await _mediator.Publish(new ProfileLanguagesChangedEvent(profileId), cancellationToken);
    }
}
