using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class PhrasalVerbsCatalogViewModel : CatalogCrudViewModelBase
{
    private readonly IPhrasalVerbCatalogService _service;
    [ObservableProperty] private CatalogPhrasalVerb? _selectedItem;
    [ObservableProperty] private string _editVerb = string.Empty;
    [ObservableProperty] private string _editParticle = string.Empty;
    [ObservableProperty] private string _editMeaning = string.Empty;
    [ObservableProperty] private string _editExample = string.Empty;
    public ObservableCollection<CatalogPhrasalVerb> Items { get; } = [];

    public PhrasalVerbsCatalogViewModel(IPhrasalVerbCatalogService service, ILanguageCatalogService languageCatalogService, ILocalizationService localization)
        : base(languageCatalogService, localization) => _service = service;
    protected override void RefreshTitle() => Title = L("Catalog_PhrasalVerbs");
    partial void OnSelectedItemChanged(CatalogPhrasalVerb? value)
    {
        if (value is null) return;
        EditVerb = value.Verb; EditParticle = value.Particle; EditMeaning = value.Meaning; EditExample = value.Example ?? string.Empty;
    }
    protected override async Task LoadItemsAsync(Guid languageId)
    {
        Items.Clear();
        foreach (var item in await _service.GetByLanguageAsync(languageId)) Items.Add(item);
        SelectedItem = Items.FirstOrDefault();
    }
    [RelayCommand] private void Add() { SelectedItem = null; EditVerb = EditParticle = EditMeaning = EditExample = string.Empty; }
    [RelayCommand] private async Task SaveAsync()
    {
        if (SelectedLanguage is null || string.IsNullOrWhiteSpace(EditVerb) || string.IsNullOrWhiteSpace(EditParticle) || string.IsNullOrWhiteSpace(EditMeaning)) return;
        if (SelectedItem is null)
            await _service.CreateAsync(new CatalogPhrasalVerb { LanguageId = SelectedLanguage.Id, Verb = EditVerb.Trim(), Particle = EditParticle.Trim(), Meaning = EditMeaning.Trim(), Example = NullIfEmpty(EditExample) });
        else { SelectedItem.Verb = EditVerb.Trim(); SelectedItem.Particle = EditParticle.Trim(); SelectedItem.Meaning = EditMeaning.Trim(); SelectedItem.Example = NullIfEmpty(EditExample); await _service.UpdateAsync(SelectedItem); }
        SetStatusSaved(); await LoadItemsAsync(SelectedLanguage.Id);
    }
    [RelayCommand] private async Task DeleteAsync() { if (SelectedItem is null || SelectedLanguage is null) return; await _service.DeleteAsync(SelectedItem.Id); StatusMessage = string.Empty; await LoadItemsAsync(SelectedLanguage.Id); }
    private static string? NullIfEmpty(string v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
}
