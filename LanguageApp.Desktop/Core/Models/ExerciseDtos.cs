using System.Text.Json.Serialization;

namespace LanguageApp.Desktop.Core.Models;

public sealed record ExercisePromptDto(
    [property: JsonPropertyName("practiceTermText")] string PracticeTermText,
    [property: JsonPropertyName("termType")] string TermType,
    [property: JsonPropertyName("targetLanguageCode")] string TargetLanguageCode,
    [property: JsonPropertyName("scenarioNative")] string ScenarioNative,
    [property: JsonPropertyName("sentenceNative")] string SentenceNative,
    [property: JsonPropertyName("sentenceTarget")] string SentenceTarget);

public sealed record ExerciseEvaluationDto(
    [property: JsonPropertyName("isCorrect")] bool IsCorrect,
    [property: JsonPropertyName("feedback")] string Feedback,
    [property: JsonPropertyName("correctExample")] string? CorrectExample);
