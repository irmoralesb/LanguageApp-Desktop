using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class AdverbsCatalogViewModel : CatalogCrudViewModelBase
{
    private readonly IAdverbCatalogService _service;
    [ObservableProperty] private CatalogAdverb? _selectedItem;
    [ObservableProperty] private string _editWord = string.Empty;
    [ObservableProperty] private string _editTranslation = string.Empty;
    [ObservableProperty] private string _editCategory = string.Empty;
    public ObservableCollection<CatalogAdverb> Items { get; } = [];

    public AdverbsCatalogViewModel(IAdverbCatalogService service, ILanguageCatalogService languageCatalogService, ILocalizationService localization)
        : base(languageCatalogService, localization) => _service = service;
    protected override void RefreshTitle() => Title = L("Catalog_Adverbs");
    partial void OnSelectedItemChanged(CatalogAdverb? value) { if (value is null) return; EditWord = value.Word; EditTranslation = value.Translation ?? string.Empty; EditCategory = value.Category ?? string.Empty; }
    protected override async Task LoadItemsAsync(Guid languageId) { Items.Clear(); foreach (var item in await _service.GetByLanguageAsync(languageId)) Items.Add(item); SelectedItem = Items.FirstOrDefault(); }
    [RelayCommand] private void Add() { SelectedItem = null; EditWord = EditTranslation = EditCategory = string.Empty; }
    [RelayCommand] private async Task SaveAsync()
    {
        if (SelectedLanguage is null || string.IsNullOrWhiteSpace(EditWord)) return;
        if (SelectedItem is null) await _service.CreateAsync(new CatalogAdverb { LanguageId = SelectedLanguage.Id, Word = EditWord.Trim(), Translation = NullIfEmpty(EditTranslation), Category = NullIfEmpty(EditCategory) });
        else { SelectedItem.Word = EditWord.Trim(); SelectedItem.Translation = NullIfEmpty(EditTranslation); SelectedItem.Category = NullIfEmpty(EditCategory); await _service.UpdateAsync(SelectedItem); }
        SetStatusSaved(); await LoadItemsAsync(SelectedLanguage.Id);
    }
    [RelayCommand] private async Task DeleteAsync() { if (SelectedItem is null || SelectedLanguage is null) return; await _service.DeleteAsync(SelectedItem.Id); StatusMessage = string.Empty; await LoadItemsAsync(SelectedLanguage.Id); }
    private static string? NullIfEmpty(string v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
}
