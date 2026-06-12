using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class AdjectivesCatalogViewModel : CatalogCrudViewModelBase
{
    private readonly IAdjectiveCatalogService _service;
    [ObservableProperty] private CatalogAdjective? _selectedItem;
    [ObservableProperty] private string _editWord = string.Empty;
    [ObservableProperty] private string _editComparative = string.Empty;
    [ObservableProperty] private string _editSuperlative = string.Empty;
    [ObservableProperty] private string _editTranslation = string.Empty;
    public ObservableCollection<CatalogAdjective> Items { get; } = [];

    public AdjectivesCatalogViewModel(IAdjectiveCatalogService service, ILanguageCatalogService languageCatalogService, ILocalizationService localization)
        : base(languageCatalogService, localization) => _service = service;
    protected override void RefreshTitle() => Title = L("Catalog_Adjectives");
    partial void OnSelectedItemChanged(CatalogAdjective? value)
    {
        if (value is null) return;
        EditWord = value.Word; EditComparative = value.ComparativeForm ?? string.Empty; EditSuperlative = value.SuperlativeForm ?? string.Empty; EditTranslation = value.Translation ?? string.Empty;
    }
    protected override async Task LoadItemsAsync(Guid languageId) { Items.Clear(); foreach (var item in await _service.GetByLanguageAsync(languageId)) Items.Add(item); SelectedItem = Items.FirstOrDefault(); }
    [RelayCommand] private void Add() { SelectedItem = null; EditWord = EditComparative = EditSuperlative = EditTranslation = string.Empty; }
    [RelayCommand] private async Task SaveAsync()
    {
        if (SelectedLanguage is null || string.IsNullOrWhiteSpace(EditWord)) return;
        if (SelectedItem is null) await _service.CreateAsync(new CatalogAdjective { LanguageId = SelectedLanguage.Id, Word = EditWord.Trim(), ComparativeForm = NullIfEmpty(EditComparative), SuperlativeForm = NullIfEmpty(EditSuperlative), Translation = NullIfEmpty(EditTranslation) });
        else { SelectedItem.Word = EditWord.Trim(); SelectedItem.ComparativeForm = NullIfEmpty(EditComparative); SelectedItem.SuperlativeForm = NullIfEmpty(EditSuperlative); SelectedItem.Translation = NullIfEmpty(EditTranslation); await _service.UpdateAsync(SelectedItem); }
        SetStatusSaved(); await LoadItemsAsync(SelectedLanguage.Id);
    }
    [RelayCommand] private async Task DeleteAsync() { if (SelectedItem is null || SelectedLanguage is null) return; await _service.DeleteAsync(SelectedItem.Id); StatusMessage = string.Empty; await LoadItemsAsync(SelectedLanguage.Id); }
    private static string? NullIfEmpty(string v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
}
