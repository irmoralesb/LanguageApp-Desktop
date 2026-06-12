using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Events;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class ProfileService : IProfileService
{
    private readonly AppDbContext _db;
    private readonly IMediator _mediator;
    private readonly ICurrentProfileContext _profileContext;
    private readonly ILocalizationService _localization;

    public ProfileService(
        AppDbContext db,
        IMediator mediator,
        ICurrentProfileContext profileContext,
        ILocalizationService localization)
    {
        _db = db;
        _mediator = mediator;
        _profileContext = profileContext;
        _localization = localization;
    }

    public async Task<IReadOnlyList<Profile>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Profiles
            .OrderByDescending(p => p.LastUsedAt ?? p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Profile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Profiles.FindAsync([id], cancellationToken);
    }

    public async Task<Profile> CreateAsync(string displayName, CancellationToken cancellationToken = default)
    {
        var profile = new Profile
        {
            Id = Guid.NewGuid(),
            DisplayName = displayName.Trim(),
            UiCulture = "en",
            CreatedAt = DateTime.UtcNow
        };

        _db.Profiles.Add(profile);

        _db.ProfileLanguages.Add(new ProfileLanguage
        {
            ProfileId = profile.Id,
            LanguageId = DatabaseInitializer.EnglishLanguageIdValue
        });

        var englishExercises = await _db.ExerciseDefinitions
            .Where(e => e.ModuleKey == "english" && e.IsEnabled)
            .ToListAsync(cancellationToken);

        foreach (var exercise in englishExercises)
        {
            _db.ProfileExercises.Add(new ProfileExercise
            {
                ProfileId = profile.Id,
                ExerciseDefinitionId = exercise.Id
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
        return profile;
    }

    public async Task UpdateAsync(Guid id, string displayName, string uiCulture, CancellationToken cancellationToken = default)
    {
        var profile = await _db.Profiles.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException("Profile not found.");

        profile.DisplayName = displayName.Trim();
        profile.UiCulture = uiCulture;
        await _db.SaveChangesAsync(cancellationToken);

        if (_profileContext.ProfileId == id)
        {
            _profileContext.SetProfile(id, profile.DisplayName, profile.UiCulture);
            _localization.SetCulture(profile.UiCulture);
        }
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var profile = await _db.Profiles.FindAsync([id], cancellationToken);
        if (profile is null) return;

        _db.Profiles.Remove(profile);
        await _db.SaveChangesAsync(cancellationToken);

        if (_profileContext.ProfileId == id)
            _profileContext.Clear();
    }

    public async Task SelectProfileAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var profile = await _db.Profiles.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException("Profile not found.");

        profile.LastUsedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        _profileContext.SetProfile(profile.Id, profile.DisplayName, profile.UiCulture);
        _localization.SetCulture(profile.UiCulture);
        await _mediator.Publish(new ProfileSelectedEvent(profile.Id, profile.DisplayName, profile.UiCulture), cancellationToken);
    }
}
