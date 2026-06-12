using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface IExerciseCatalogService
{
    Task<IReadOnlyList<ExerciseDefinition>> GetCatalogAsync(string? moduleKey = null, CancellationToken cancellationToken = default);
    Task SetExerciseEnabledAsync(Guid exerciseId, bool isEnabled, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExerciseDefinition>> GetProfileExercisesAsync(Guid profileId, string? moduleKey = null, CancellationToken cancellationToken = default);
    Task SetProfileExercisesAsync(Guid profileId, IReadOnlyList<Guid> exerciseIds, CancellationToken cancellationToken = default);
}
