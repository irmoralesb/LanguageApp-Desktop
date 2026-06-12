using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class CollocationsCatalogViewModel : CatalogCrudViewModelBase
{
    private readonly ICollocationCatalogService _service;
    [ObservableProperty] private CatalogCollocation? _selectedItem;
    [ObservableProperty] private string _editPhrase = string.Empty;
    [ObservableProperty] private string _editMeaning = string.Empty;
    [ObservableProperty] private string _editExample = string.Empty;
    public ObservableCollection<CatalogCollocation> Items { get; } = [];

    public CollocationsCatalogViewModel(ICollocationCatalogService service, ILanguageCatalogService languageCatalogService, ILocalizationService localization)
        : base(languageCatalogService, localization) => _service = service;
    protected override void RefreshTitle() => Title = L("Catalog_Collocations");
    partial void OnSelectedItemChanged(CatalogCollocation? value) { if (value is null) return; EditPhrase = value.Phrase; EditMeaning = value.Meaning ?? string.Empty; EditExample = value.Example ?? string.Empty; }
    protected override async Task LoadItemsAsync(Guid languageId) { Items.Clear(); foreach (var item in await _service.GetByLanguageAsync(languageId)) Items.Add(item); SelectedItem = Items.FirstOrDefault(); }
    [RelayCommand] private void Add() { SelectedItem = null; EditPhrase = EditMeaning = EditExample = string.Empty; }
    [RelayCommand] private async Task SaveAsync()
    {
        if (SelectedLanguage is null || string.IsNullOrWhiteSpace(EditPhrase)) return;
        if (SelectedItem is null) await _service.CreateAsync(new CatalogCollocation { LanguageId = SelectedLanguage.Id, Phrase = EditPhrase.Trim(), Meaning = NullIfEmpty(EditMeaning), Example = NullIfEmpty(EditExample) });
        else { SelectedItem.Phrase = EditPhrase.Trim(); SelectedItem.Meaning = NullIfEmpty(EditMeaning); SelectedItem.Example = NullIfEmpty(EditExample); await _service.UpdateAsync(SelectedItem); }
        SetStatusSaved(); await LoadItemsAsync(SelectedLanguage.Id);
    }
    [RelayCommand] private async Task DeleteAsync() { if (SelectedItem is null || SelectedLanguage is null) return; await _service.DeleteAsync(SelectedItem.Id); StatusMessage = string.Empty; await LoadItemsAsync(SelectedLanguage.Id); }
    private static string? NullIfEmpty(string v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
}
