using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public abstract partial class CatalogCrudViewModelBase : LocalizedViewModelBase
{
    protected readonly ILanguageCatalogService LanguageCatalogService;

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _saveText = string.Empty;
    [ObservableProperty] private string _deleteText = string.Empty;
    [ObservableProperty] private string _addText = string.Empty;
    [ObservableProperty] private string _languageLabel = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private Language? _selectedLanguage;

    public ObservableCollection<Language> Languages { get; } = [];

    protected CatalogCrudViewModelBase(ILanguageCatalogService languageCatalogService, ILocalizationService localization)
        : base(localization)
    {
        LanguageCatalogService = languageCatalogService;
        _ = InitializeAsync();
    }

    protected override void RefreshLocalizedStrings()
    {
        SaveText = L("Mgmt_Save");
        DeleteText = L("Mgmt_Delete");
        AddText = L("Catalog_Add");
        LanguageLabel = L("Catalog_Language");
        RefreshTitle();
    }

    protected abstract void RefreshTitle();

    private async Task InitializeAsync()
    {
        var languages = await LanguageCatalogService.GetCatalogAsync();
        Languages.Clear();
        foreach (var language in languages)
            Languages.Add(language);
        SelectedLanguage = Languages.FirstOrDefault(l => l.IsEnabled) ?? Languages.FirstOrDefault();
    }

    partial void OnSelectedLanguageChanged(Language? value)
    {
        if (value is not null)
            _ = LoadItemsAsync(value.Id);
    }

    protected abstract Task LoadItemsAsync(Guid languageId);

    protected void SetStatusSaved() => StatusMessage = L("Mgmt_Status_Saved");
}
