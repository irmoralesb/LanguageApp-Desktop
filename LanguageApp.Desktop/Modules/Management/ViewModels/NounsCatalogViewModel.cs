using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class NounsCatalogViewModel : CatalogCrudViewModelBase
{
    private readonly INounCatalogService _service;

    [ObservableProperty] private CatalogNoun? _selectedNoun;
    [ObservableProperty] private string _editWord = string.Empty;
    [ObservableProperty] private string _editPluralForm = string.Empty;
    [ObservableProperty] private string _editTranslation = string.Empty;

    public ObservableCollection<CatalogNoun> Nouns { get; } = [];

    public NounsCatalogViewModel(INounCatalogService service, ILanguageCatalogService languageCatalogService, ILocalizationService localization)
        : base(languageCatalogService, localization) => _service = service;

    protected override void RefreshTitle() => Title = L("Catalog_Nouns");

    partial void OnSelectedNounChanged(CatalogNoun? value)
    {
        if (value is null) return;
        EditWord = value.Word;
        EditPluralForm = value.PluralForm ?? string.Empty;
        EditTranslation = value.Translation ?? string.Empty;
    }

    protected override async Task LoadItemsAsync(Guid languageId)
    {
        var items = await _service.GetByLanguageAsync(languageId);
        Nouns.Clear();
        foreach (var item in items) Nouns.Add(item);
        SelectedNoun = Nouns.FirstOrDefault();
    }

    [RelayCommand] private void Add()
    {
        SelectedNoun = null;
        EditWord = string.Empty;
        EditPluralForm = string.Empty;
        EditTranslation = string.Empty;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (SelectedLanguage is null || string.IsNullOrWhiteSpace(EditWord)) return;
        if (SelectedNoun is null)
        {
            await _service.CreateAsync(new CatalogNoun
            {
                LanguageId = SelectedLanguage.Id,
                Word = EditWord.Trim(),
                PluralForm = string.IsNullOrWhiteSpace(EditPluralForm) ? null : EditPluralForm.Trim(),
                Translation = string.IsNullOrWhiteSpace(EditTranslation) ? null : EditTranslation.Trim()
            });
        }
        else
        {
            SelectedNoun.Word = EditWord.Trim();
            SelectedNoun.PluralForm = string.IsNullOrWhiteSpace(EditPluralForm) ? null : EditPluralForm.Trim();
            SelectedNoun.Translation = string.IsNullOrWhiteSpace(EditTranslation) ? null : EditTranslation.Trim();
            await _service.UpdateAsync(SelectedNoun);
        }
        SetStatusSaved();
        await LoadItemsAsync(SelectedLanguage.Id);
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedNoun is null || SelectedLanguage is null) return;
        await _service.DeleteAsync(SelectedNoun.Id);
        StatusMessage = string.Empty;
        await LoadItemsAsync(SelectedLanguage.Id);
    }
}
