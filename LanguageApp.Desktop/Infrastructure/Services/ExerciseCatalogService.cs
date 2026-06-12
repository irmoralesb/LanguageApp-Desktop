using LanguageApp.Desktop.Core.Events;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class ExerciseCatalogService : IExerciseCatalogService
{
    private readonly AppDbContext _db;
    private readonly IMediator _mediator;

    public ExerciseCatalogService(AppDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    public async Task<IReadOnlyList<ExerciseDefinition>> GetCatalogAsync(string? moduleKey = null, CancellationToken cancellationToken = default)
    {
        var query = _db.ExerciseDefinitions.AsQueryable();
        if (!string.IsNullOrWhiteSpace(moduleKey))
            query = query.Where(e => e.ModuleKey == moduleKey);

        return await query
            .OrderBy(e => e.SortOrder)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task SetExerciseEnabledAsync(Guid exerciseId, bool isEnabled, CancellationToken cancellationToken = default)
    {
        var exercise = await _db.ExerciseDefinitions.FindAsync([exerciseId], cancellationToken)
            ?? throw new InvalidOperationException("Exercise not found.");

        exercise.IsEnabled = isEnabled;
        await _db.SaveChangesAsync(cancellationToken);
        await _mediator.Publish(new ExerciseCatalogChangedEvent(), cancellationToken);
    }

    public async Task<IReadOnlyList<ExerciseDefinition>> GetProfileExercisesAsync(Guid profileId, string? moduleKey = null, CancellationToken cancellationToken = default)
    {
        var query = _db.ProfileExercises
            .Where(pe => pe.ProfileId == profileId)
            .Select(pe => pe.ExerciseDefinition)
            .Where(e => e.IsEnabled);

        if (!string.IsNullOrWhiteSpace(moduleKey))
            query = query.Where(e => e.ModuleKey == moduleKey);

        return await query
            .OrderBy(e => e.SortOrder)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task SetProfileExercisesAsync(Guid profileId, IReadOnlyList<Guid> exerciseIds, CancellationToken cancellationToken = default)
    {
        var enabledIds = await _db.ExerciseDefinitions
            .Where(e => e.IsEnabled && exerciseIds.Contains(e.Id))
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);

        var existing = await _db.ProfileExercises
            .Where(pe => pe.ProfileId == profileId)
            .ToListAsync(cancellationToken);

        _db.ProfileExercises.RemoveRange(existing);

        foreach (var exerciseId in enabledIds)
        {
            _db.ProfileExercises.Add(new ProfileExercise
            {
                ProfileId = profileId,
                ExerciseDefinitionId = exerciseId
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
        await _mediator.Publish(new ProfileExercisesChangedEvent(profileId), cancellationToken);
    }
}
