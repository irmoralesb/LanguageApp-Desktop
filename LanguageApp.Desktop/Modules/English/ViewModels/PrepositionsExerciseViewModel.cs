using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Models;
using LanguageApp.Desktop.Infrastructure.Llm;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.English.ViewModels;

public sealed partial class PrepositionsExerciseViewModel : LocalizedViewModelBase
{
    private readonly ICurrentProfileContext _profileContext;
    private readonly ILlmExerciseService _llmExerciseService;

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _submitText = string.Empty;
    [ObservableProperty] private string _newExerciseText = string.Empty;
    [ObservableProperty] private string _yourAnswerLabel = string.Empty;
    [ObservableProperty] private string _scenarioNative = string.Empty;
    [ObservableProperty] private string _sentenceNative = string.Empty;
    [ObservableProperty] private string _userAnswer = string.Empty;
    [ObservableProperty] private string _feedback = string.Empty;
    [ObservableProperty] private bool _isCorrect;
    [ObservableProperty] private bool _hasResult;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private string _loadingText = string.Empty;

    private ExercisePromptDto? _currentPrompt;

    public PrepositionsExerciseViewModel(
        ICurrentProfileContext profileContext,
        ILlmExerciseService llmExerciseService,
        ILocalizationService localization) : base(localization)
    {
        _profileContext = profileContext;
        _llmExerciseService = llmExerciseService;
        _ = GenerateExerciseAsync();
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("Exercise_Prepositions");
        SubmitText = L("English_Submit");
        NewExerciseText = L("English_NewExercise");
        YourAnswerLabel = L("English_YourAnswer");
        LoadingText = L("Loading");
    }

    [RelayCommand]
    private async Task GenerateExerciseAsync()
    {
        if (!_profileContext.ProfileId.HasValue) return;

        IsBusy = true;
        HasResult = false;
        ErrorMessage = string.Empty;
        Feedback = string.Empty;
        UserAnswer = string.Empty;

        try
        {
            _currentPrompt = await _llmExerciseService.GeneratePrepositionExerciseAsync(_profileContext.ProfileId.Value);
            ScenarioNative = _currentPrompt.ScenarioNative;
            SentenceNative = _currentPrompt.SentenceNative;
        }
        catch (LlmConfigurationException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch
        {
            ErrorMessage = L("Error_Generic");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SubmitAnswerAsync()
    {
        if (!_profileContext.ProfileId.HasValue || _currentPrompt is null || string.IsNullOrWhiteSpace(UserAnswer))
            return;

        IsBusy = true;
        ErrorMessage = string.Empty;

        try
        {
            var evaluation = await _llmExerciseService.EvaluateAnswerAsync(
                _profileContext.ProfileId.Value,
                _currentPrompt,
                UserAnswer);

            IsCorrect = evaluation.IsCorrect;
            Feedback = evaluation.IsCorrect
                ? evaluation.Feedback
                : $"{evaluation.Feedback}\n{evaluation.CorrectExample}";
            HasResult = true;
        }
        catch (LlmConfigurationException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch
        {
            ErrorMessage = L("Error_Generic");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
