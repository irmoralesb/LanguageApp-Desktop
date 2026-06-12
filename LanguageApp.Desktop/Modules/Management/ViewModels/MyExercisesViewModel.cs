using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class MyExercisesViewModel : LocalizedViewModelBase
{
    private readonly ICurrentProfileContext _profileContext;
    private readonly IExerciseCatalogService _exerciseCatalogService;

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _saveText = string.Empty;
    [ObservableProperty] private string _enabledLabel = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<SelectableExerciseItem> Exercises { get; } = [];

    public MyExercisesViewModel(
        ICurrentProfileContext profileContext,
        IExerciseCatalogService exerciseCatalogService,
        ILocalizationService localization) : base(localization)
    {
        _profileContext = profileContext;
        _exerciseCatalogService = exerciseCatalogService;
        _ = LoadAsync();
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("Mgmt_MyExercises");
        SaveText = L("Mgmt_Save");
        EnabledLabel = L("Mgmt_Enabled");
        foreach (var item in Exercises)
            item.RefreshName(L);
    }

    private async Task LoadAsync()
    {
        if (!_profileContext.ProfileId.HasValue) return;

        var catalog = await _exerciseCatalogService.GetCatalogAsync();
        var selected = await _exerciseCatalogService.GetProfileExercisesAsync(_profileContext.ProfileId.Value);
        var selectedIds = selected.Select(e => e.Id).ToHashSet();

        Exercises.Clear();
        foreach (var exercise in catalog.Where(e => e.IsEnabled))
        {
            Exercises.Add(new SelectableExerciseItem(
                exercise.Id,
                exercise.NameResourceKey,
                exercise.ModuleKey,
                selectedIds.Contains(exercise.Id),
                L));
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!_profileContext.ProfileId.HasValue) return;

        var ids = Exercises.Where(e => e.IsSelected).Select(e => e.Id).ToList();
        await _exerciseCatalogService.SetProfileExercisesAsync(_profileContext.ProfileId.Value, ids);
        StatusMessage = L("Mgmt_Status_Saved");
    }
}

public sealed partial class SelectableExerciseItem : ObservableObject
{
    private readonly string _nameKey;

    public Guid Id { get; }
    public string ModuleKey { get; }

    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private bool _isSelected;

    public SelectableExerciseItem(Guid id, string nameKey, string moduleKey, bool isSelected, Func<string, string> localize)
    {
        Id = id;
        _nameKey = nameKey;
        ModuleKey = moduleKey;
        _isSelected = isSelected;
        RefreshName(localize);
    }

    public void RefreshName(Func<string, string> localize) => Name = localize(_nameKey);
}
