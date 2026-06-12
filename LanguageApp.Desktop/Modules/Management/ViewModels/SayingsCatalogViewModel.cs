using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class SayingsCatalogViewModel : CatalogCrudViewModelBase
{
    private readonly ISayingCatalogService _service;
    [ObservableProperty] private CatalogSaying? _selectedItem;
    [ObservableProperty] private string _editText = string.Empty;
    [ObservableProperty] private string _editMeaning = string.Empty;
    public ObservableCollection<CatalogSaying> Items { get; } = [];

    public SayingsCatalogViewModel(ISayingCatalogService service, ILanguageCatalogService languageCatalogService, ILocalizationService localization)
        : base(languageCatalogService, localization) => _service = service;
    protected override void RefreshTitle() => Title = L("Catalog_Sayings");
    partial void OnSelectedItemChanged(CatalogSaying? value) { if (value is null) return; EditText = value.Text; EditMeaning = value.Meaning ?? string.Empty; }
    protected override async Task LoadItemsAsync(Guid languageId) { Items.Clear(); foreach (var item in await _service.GetByLanguageAsync(languageId)) Items.Add(item); SelectedItem = Items.FirstOrDefault(); }
    [RelayCommand] private void Add() { SelectedItem = null; EditText = EditMeaning = string.Empty; }
    [RelayCommand] private async Task SaveAsync()
    {
        if (SelectedLanguage is null || string.IsNullOrWhiteSpace(EditText)) return;
        if (SelectedItem is null) await _service.CreateAsync(new CatalogSaying { LanguageId = SelectedLanguage.Id, Text = EditText.Trim(), Meaning = NullIfEmpty(EditMeaning) });
        else { SelectedItem.Text = EditText.Trim(); SelectedItem.Meaning = NullIfEmpty(EditMeaning); await _service.UpdateAsync(SelectedItem); }
        SetStatusSaved(); await LoadItemsAsync(SelectedLanguage.Id);
    }
    [RelayCommand] private async Task DeleteAsync() { if (SelectedItem is null || SelectedLanguage is null) return; await _service.DeleteAsync(SelectedItem.Id); StatusMessage = string.Empty; await LoadItemsAsync(SelectedLanguage.Id); }
    private static string? NullIfEmpty(string v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
}
