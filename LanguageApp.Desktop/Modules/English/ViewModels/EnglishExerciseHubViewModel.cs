using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Modules.English.Services;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.English.ViewModels;

public sealed partial class EnglishExerciseHubViewModel : LocalizedViewModelBase
{
    private readonly ICurrentProfileContext _profileContext;
    private readonly IExerciseCatalogService _exerciseCatalogService;
    private readonly IShellNavigationService _navigation;

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _startText = string.Empty;

    public ObservableCollection<EnglishExerciseItemViewModel> Exercises { get; } = [];

    public EnglishExerciseHubViewModel(
        ICurrentProfileContext profileContext,
        IExerciseCatalogService exerciseCatalogService,
        IShellNavigationService navigation,
        EnglishHubRefreshService refreshService,
        ILocalizationService localization) : base(localization)
    {
        _profileContext = profileContext;
        _exerciseCatalogService = exerciseCatalogService;
        _navigation = navigation;
        refreshService.ExercisesRefreshRequested += (_, _) => _ = LoadAsync();
        _ = LoadAsync();
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("English_ExerciseHub");
        StartText = L("English_Start");
        foreach (var item in Exercises)
            item.RefreshName(L);
    }

    private async Task LoadAsync()
    {
        if (!_profileContext.ProfileId.HasValue) return;

        var exercises = await _exerciseCatalogService.GetProfileExercisesAsync(_profileContext.ProfileId.Value, "english");
        Exercises.Clear();
        foreach (var exercise in exercises)
        {
            Exercises.Add(new EnglishExerciseItemViewModel(
                exercise.Key,
                exercise.NameResourceKey,
                exercise.DescriptionResourceKey,
                L,
                StartExercise));
        }
    }

    private void StartExercise(string exerciseKey)
    {
        switch (exerciseKey)
        {
            case "prepositions":
                _navigation.NavigateTo<PrepositionsExerciseViewModel>();
                break;
            default:
                _navigation.NavigateTo<ExercisePlaceholderViewModel>();
                break;
        }
    }

}

public sealed partial class EnglishExerciseItemViewModel : ObservableObject
{
    private readonly string _nameKey;
    private readonly string _descKey;
    private readonly Action<string> _onStart;

    public string Key { get; }

    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _description = string.Empty;

    public EnglishExerciseItemViewModel(string key, string nameKey, string descKey, Func<string, string> localize, Action<string> onStart)
    {
        Key = key;
        _nameKey = nameKey;
        _descKey = descKey;
        _onStart = onStart;
        RefreshName(localize);
    }

    public void RefreshName(Func<string, string> localize)
    {
        Name = localize(_nameKey);
        Description = localize(_descKey);
    }

    [RelayCommand]
    private void Start() => _onStart(Key);
}
