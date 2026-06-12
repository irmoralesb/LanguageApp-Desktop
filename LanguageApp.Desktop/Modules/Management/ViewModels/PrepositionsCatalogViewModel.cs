using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class PrepositionsCatalogViewModel : CatalogCrudViewModelBase
{
    private readonly IPrepositionCatalogService _service;
    [ObservableProperty] private CatalogPreposition? _selectedItem;
    [ObservableProperty] private string _editWord = string.Empty;
    [ObservableProperty] private string _editMeaning = string.Empty;
    [ObservableProperty] private string _editExample = string.Empty;
    public ObservableCollection<CatalogPreposition> Items { get; } = [];

    public PrepositionsCatalogViewModel(IPrepositionCatalogService service, ILanguageCatalogService languageCatalogService, ILocalizationService localization)
        : base(languageCatalogService, localization) => _service = service;
    protected override void RefreshTitle() => Title = L("Catalog_Prepositions");
    partial void OnSelectedItemChanged(CatalogPreposition? value)
    {
        if (value is null) return;
        EditWord = value.Word; EditMeaning = value.Meaning ?? string.Empty; EditExample = value.Example ?? string.Empty;
    }
    protected override async Task LoadItemsAsync(Guid languageId)
    {
        Items.Clear();
        foreach (var item in await _service.GetByLanguageAsync(languageId)) Items.Add(item);
        SelectedItem = Items.FirstOrDefault();
    }
    [RelayCommand] private void Add() { SelectedItem = null; EditWord = EditMeaning = EditExample = string.Empty; }
    [RelayCommand] private async Task SaveAsync()
    {
        if (SelectedLanguage is null || string.IsNullOrWhiteSpace(EditWord)) return;
        if (SelectedItem is null)
            await _service.CreateAsync(new CatalogPreposition { LanguageId = SelectedLanguage.Id, Word = EditWord.Trim(), Meaning = NullIfEmpty(EditMeaning), Example = NullIfEmpty(EditExample) });
        else { SelectedItem.Word = EditWord.Trim(); SelectedItem.Meaning = NullIfEmpty(EditMeaning); SelectedItem.Example = NullIfEmpty(EditExample); await _service.UpdateAsync(SelectedItem); }
        SetStatusSaved(); await LoadItemsAsync(SelectedLanguage.Id);
    }
    [RelayCommand] private async Task DeleteAsync() { if (SelectedItem is null || SelectedLanguage is null) return; await _service.DeleteAsync(SelectedItem.Id); StatusMessage = string.Empty; await LoadItemsAsync(SelectedLanguage.Id); }
    private static string? NullIfEmpty(string v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
}
