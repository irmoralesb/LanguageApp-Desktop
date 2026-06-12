using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Models;
using Microsoft.Extensions.AI;

namespace LanguageApp.Desktop.Infrastructure.Llm;

public sealed class LlmExerciseService : ILlmExerciseService
{
    private static readonly string[] SampleTerms =
    [
        "on|preposition|Used to indicate position on a surface",
        "in|preposition|Used to indicate being inside something",
        "at|preposition|Used to indicate a specific point or location",
        "for|preposition|Used to indicate purpose or duration",
        "with|preposition|Used to indicate accompaniment or means"
    ];

    private readonly IChatClientFactory _chatClientFactory;
    private readonly Random _random = new();

    public LlmExerciseService(IChatClientFactory chatClientFactory)
    {
        _chatClientFactory = chatClientFactory;
    }

    public async Task<ExercisePromptDto> GeneratePrepositionExerciseAsync(Guid profileId, CancellationToken cancellationToken = default)
    {
        var client = _chatClientFactory.CreateForProfile(profileId);
        var sample = SampleTerms[_random.Next(SampleTerms.Length)].Split('|');
        var practiceTerm = sample[0];
        var termType = sample[1];
        var definition = sample[2];

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, PrepositionPrompts.GenerationSystem),
            new(ChatRole.User, PrepositionPrompts.BuildGenerationUserMessage(
                practiceTerm, termType, definition, "Spanish", "English"))
        };

        var response = await client.GetResponseAsync<ExercisePromptDto>(messages, cancellationToken: cancellationToken);
        return response.Result;
    }

    public async Task<ExerciseEvaluationDto> EvaluateAnswerAsync(
        Guid profileId,
        ExercisePromptDto prompt,
        string userAnswer,
        CancellationToken cancellationToken = default)
    {
        var client = _chatClientFactory.CreateForProfile(profileId);

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, PrepositionPrompts.EvaluationSystem),
            new(ChatRole.User, PrepositionPrompts.BuildEvaluationUserMessage(
                prompt.PracticeTermText,
                prompt.TermType,
                prompt.TargetLanguageCode,
                prompt.SentenceTarget,
                userAnswer))
        };

        var response = await client.GetResponseAsync<ExerciseEvaluationDto>(messages, cancellationToken: cancellationToken);
        return response.Result;
    }
}
