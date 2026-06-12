using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class MyLanguagesViewModel : LocalizedViewModelBase
{
    private readonly ICurrentProfileContext _profileContext;
    private readonly ILanguageCatalogService _languageCatalogService;

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _saveText = string.Empty;
    [ObservableProperty] private string _enabledLabel = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<SelectableLanguageItem> Languages { get; } = [];

    public MyLanguagesViewModel(
        ICurrentProfileContext profileContext,
        ILanguageCatalogService languageCatalogService,
        ILocalizationService localization) : base(localization)
    {
        _profileContext = profileContext;
        _languageCatalogService = languageCatalogService;
        _ = LoadAsync();
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("Mgmt_MyLanguages");
        SaveText = L("Mgmt_Save");
        EnabledLabel = L("Mgmt_Enabled");
    }

    private async Task LoadAsync()
    {
        if (!_profileContext.ProfileId.HasValue) return;

        var catalog = await _languageCatalogService.GetCatalogAsync();
        var selected = await _languageCatalogService.GetProfileLanguagesAsync(_profileContext.ProfileId.Value);
        var selectedIds = selected.Select(l => l.Id).ToHashSet();

        Languages.Clear();
        foreach (var language in catalog.Where(l => l.IsEnabled))
        {
            Languages.Add(new SelectableLanguageItem(language.Id, language.Name, selectedIds.Contains(language.Id)));
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!_profileContext.ProfileId.HasValue) return;

        var ids = Languages.Where(l => l.IsSelected).Select(l => l.Id).ToList();
        await _languageCatalogService.SetProfileLanguagesAsync(_profileContext.ProfileId.Value, ids);
        StatusMessage = L("Mgmt_Status_Saved");
    }
}

public sealed partial class SelectableLanguageItem : ObservableObject
{
    public Guid Id { get; }
    public string Name { get; }

    [ObservableProperty] private bool _isSelected;

    public SelectableLanguageItem(Guid id, string name, bool isSelected)
    {
        Id = id;
        Name = name;
        _isSelected = isSelected;
    }
}
