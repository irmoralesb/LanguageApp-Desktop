using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class ExerciseCatalogViewModel : LocalizedViewModelBase
{
    private readonly IExerciseCatalogService _exerciseCatalogService;

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _enabledLabel = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<ExerciseCatalogItemViewModel> Exercises { get; } = [];

    public ExerciseCatalogViewModel(
        IExerciseCatalogService exerciseCatalogService,
        ILocalizationService localization) : base(localization)
    {
        _exerciseCatalogService = exerciseCatalogService;
        _ = LoadAsync();
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("Mgmt_ExerciseCatalog");
        EnabledLabel = L("Mgmt_Enabled");
        RefreshExerciseNames();
    }

    private void RefreshExerciseNames()
    {
        foreach (var item in Exercises)
            item.RefreshName(L);
    }

    private async Task LoadAsync()
    {
        var exercises = await _exerciseCatalogService.GetCatalogAsync();
        Exercises.Clear();
        foreach (var exercise in exercises)
        {
            Exercises.Add(new ExerciseCatalogItemViewModel(
                exercise.Id,
                exercise.NameResourceKey,
                exercise.DescriptionResourceKey,
                exercise.ModuleKey,
                exercise.IsEnabled,
                L,
                OnToggleAsync));
        }
    }

    private async Task OnToggleAsync(Guid exerciseId, bool isEnabled)
    {
        await _exerciseCatalogService.SetExerciseEnabledAsync(exerciseId, isEnabled);
        StatusMessage = L("Mgmt_Status_Saved");
    }
}

public sealed partial class ExerciseCatalogItemViewModel : ObservableObject
{
    private readonly Func<Guid, bool, Task> _onToggle;
    private readonly string _nameKey;
    private readonly string _descKey;
    private readonly Func<string, string> _localize;

    public Guid Id { get; }
    public string ModuleKey { get; }

    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private bool _isEnabled;

    public ExerciseCatalogItemViewModel(
        Guid id,
        string nameKey,
        string descKey,
        string moduleKey,
        bool isEnabled,
        Func<string, string> localize,
        Func<Guid, bool, Task> onToggle)
    {
        Id = id;
        _nameKey = nameKey;
        _descKey = descKey;
        ModuleKey = moduleKey;
        _localize = localize;
        _onToggle = onToggle;
        _isEnabled = isEnabled;
        RefreshName(localize);
    }

    public void RefreshName(Func<string, string> localize)
    {
        Name = localize(_nameKey);
        Description = localize(_descKey);
    }

    partial void OnIsEnabledChanged(bool value) => _ = _onToggle(Id, value);
}
