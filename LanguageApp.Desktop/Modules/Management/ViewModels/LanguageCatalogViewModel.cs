using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class LanguageCatalogViewModel : LocalizedViewModelBase
{
    private readonly ILanguageCatalogService _languageCatalogService;

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _enabledLabel = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<LanguageCatalogItemViewModel> Languages { get; } = [];

    public LanguageCatalogViewModel(
        ILanguageCatalogService languageCatalogService,
        ILocalizationService localization) : base(localization)
    {
        _languageCatalogService = languageCatalogService;
        _ = LoadAsync();
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("Mgmt_LanguageCatalog");
        EnabledLabel = L("Mgmt_Enabled");
    }

    private async Task LoadAsync()
    {
        var languages = await _languageCatalogService.GetCatalogAsync();
        Languages.Clear();
        foreach (var language in languages)
        {
            Languages.Add(new LanguageCatalogItemViewModel(language.Id, language.Name, language.ModuleKey, language.IsEnabled, OnToggleAsync));
        }
    }

    private async Task OnToggleAsync(Guid languageId, bool isEnabled)
    {
        await _languageCatalogService.SetLanguageEnabledAsync(languageId, isEnabled);
        StatusMessage = L("Mgmt_Status_Saved");
    }
}

public sealed partial class LanguageCatalogItemViewModel : ObservableObject
{
    private readonly Func<Guid, bool, Task> _onToggle;

    public Guid Id { get; }
    public string Name { get; }
    public string ModuleKey { get; }

    [ObservableProperty] private bool _isEnabled;

    public LanguageCatalogItemViewModel(Guid id, string name, string moduleKey, bool isEnabled, Func<Guid, bool, Task> onToggle)
    {
        Id = id;
        Name = name;
        ModuleKey = moduleKey;
        _onToggle = onToggle;
        _isEnabled = isEnabled;
    }

    partial void OnIsEnabledChanged(bool value) => _ = _onToggle(Id, value);
}
