using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class ContractionsCatalogViewModel : CatalogCrudViewModelBase
{
    private readonly IContractionCatalogService _service;
    [ObservableProperty] private CatalogContraction? _selectedItem;
    [ObservableProperty] private string _editContraction = string.Empty;
    [ObservableProperty] private string _editFullForm = string.Empty;
    [ObservableProperty] private string _editExample = string.Empty;
    public ObservableCollection<CatalogContraction> Items { get; } = [];

    public ContractionsCatalogViewModel(IContractionCatalogService service, ILanguageCatalogService languageCatalogService, ILocalizationService localization)
        : base(languageCatalogService, localization) => _service = service;
    protected override void RefreshTitle() => Title = L("Catalog_Contractions");
    partial void OnSelectedItemChanged(CatalogContraction? value) { if (value is null) return; EditContraction = value.Contraction; EditFullForm = value.FullForm; EditExample = value.Example ?? string.Empty; }
    protected override async Task LoadItemsAsync(Guid languageId) { Items.Clear(); foreach (var item in await _service.GetByLanguageAsync(languageId)) Items.Add(item); SelectedItem = Items.FirstOrDefault(); }
    [RelayCommand] private void Add() { SelectedItem = null; EditContraction = EditFullForm = EditExample = string.Empty; }
    [RelayCommand] private async Task SaveAsync()
    {
        if (SelectedLanguage is null || string.IsNullOrWhiteSpace(EditContraction) || string.IsNullOrWhiteSpace(EditFullForm)) return;
        if (SelectedItem is null) await _service.CreateAsync(new CatalogContraction { LanguageId = SelectedLanguage.Id, Contraction = EditContraction.Trim(), FullForm = EditFullForm.Trim(), Example = NullIfEmpty(EditExample) });
        else { SelectedItem.Contraction = EditContraction.Trim(); SelectedItem.FullForm = EditFullForm.Trim(); SelectedItem.Example = NullIfEmpty(EditExample); await _service.UpdateAsync(SelectedItem); }
        SetStatusSaved(); await LoadItemsAsync(SelectedLanguage.Id);
    }
    [RelayCommand] private async Task DeleteAsync() { if (SelectedItem is null || SelectedLanguage is null) return; await _service.DeleteAsync(SelectedItem.Id); StatusMessage = string.Empty; await LoadItemsAsync(SelectedLanguage.Id); }
    private static string? NullIfEmpty(string v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
}
