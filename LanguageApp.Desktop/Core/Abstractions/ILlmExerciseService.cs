using LanguageApp.Desktop.Core.Models;

namespace LanguageApp.Desktop.Core.Abstractions;

public interface ILlmExerciseService
{
    Task<ExercisePromptDto> GeneratePrepositionExerciseAsync(Guid profileId, CancellationToken cancellationToken = default);
    Task<ExerciseEvaluationDto> EvaluateAnswerAsync(Guid profileId, ExercisePromptDto prompt, string userAnswer, CancellationToken cancellationToken = default);
}
