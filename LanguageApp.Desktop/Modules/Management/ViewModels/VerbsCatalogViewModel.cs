using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class VerbsCatalogViewModel : CatalogCrudViewModelBase
{
    private static readonly string[] Pronouns = ["I", "you", "he", "she", "it", "we", "they"];
    private const string PresentSimple = "present_simple";

    private readonly IVerbCatalogService _service;

    [ObservableProperty] private CatalogVerb? _selectedVerb;
    [ObservableProperty] private string _editInfinitive = string.Empty;
    [ObservableProperty] private string _editTranslation = string.Empty;
    [ObservableProperty] private string _editNotes = string.Empty;

    public ObservableCollection<CatalogVerb> Verbs { get; } = [];
    public ObservableCollection<ConjugationRowViewModel> Conjugations { get; } = [];

    public VerbsCatalogViewModel(IVerbCatalogService service, ILanguageCatalogService languageCatalogService, ILocalizationService localization)
        : base(languageCatalogService, localization) => _service = service;

    protected override void RefreshTitle() => Title = L("Catalog_Verbs");

    partial void OnSelectedVerbChanged(CatalogVerb? value) => _ = LoadVerbDetailsAsync(value);

    private async Task LoadVerbDetailsAsync(CatalogVerb? verb)
    {
        Conjugations.Clear();
        if (verb is null)
        {
            EditInfinitive = string.Empty;
            EditTranslation = string.Empty;
            EditNotes = string.Empty;
            return;
        }

        var full = await _service.GetWithConjugationsAsync(verb.Id);
        if (full is null) return;
        EditInfinitive = full.Infinitive;
        EditTranslation = full.Translation ?? string.Empty;
        EditNotes = full.Notes ?? string.Empty;
        foreach (var pronoun in Pronouns)
        {
            var existing = full.Conjugations.FirstOrDefault(c => c.Pronoun == pronoun && c.Tense == PresentSimple);
            Conjugations.Add(new ConjugationRowViewModel(pronoun, PresentSimple, existing?.Form ?? string.Empty));
        }
    }

    protected override async Task LoadItemsAsync(Guid languageId)
    {
        var items = await _service.GetByLanguageAsync(languageId);
        Verbs.Clear();
        foreach (var item in items) Verbs.Add(item);
        SelectedVerb = Verbs.FirstOrDefault();
    }

    [RelayCommand] private void Add()
    {
        SelectedVerb = null;
        EditInfinitive = string.Empty;
        EditTranslation = string.Empty;
        EditNotes = string.Empty;
        Conjugations.Clear();
        foreach (var pronoun in Pronouns)
            Conjugations.Add(new ConjugationRowViewModel(pronoun, PresentSimple, string.Empty));
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (SelectedLanguage is null || string.IsNullOrWhiteSpace(EditInfinitive)) return;
        var conjugations = Conjugations.Select(c => new CatalogVerbConjugation
        {
            Tense = c.Tense,
            Pronoun = c.Pronoun,
            Form = c.Form.Trim()
        }).ToList();

        if (SelectedVerb is null)
        {
            await _service.CreateAsync(new CatalogVerb
            {
                LanguageId = SelectedLanguage.Id,
                Infinitive = EditInfinitive.Trim(),
                Translation = string.IsNullOrWhiteSpace(EditTranslation) ? null : EditTranslation.Trim(),
                Notes = string.IsNullOrWhiteSpace(EditNotes) ? null : EditNotes.Trim()
            }, conjugations);
        }
        else
        {
            SelectedVerb.Infinitive = EditInfinitive.Trim();
            SelectedVerb.Translation = string.IsNullOrWhiteSpace(EditTranslation) ? null : EditTranslation.Trim();
            SelectedVerb.Notes = string.IsNullOrWhiteSpace(EditNotes) ? null : EditNotes.Trim();
            await _service.UpdateAsync(SelectedVerb, conjugations);
        }
        SetStatusSaved();
        await LoadItemsAsync(SelectedLanguage.Id);
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedVerb is null || SelectedLanguage is null) return;
        await _service.DeleteAsync(SelectedVerb.Id);
        StatusMessage = string.Empty;
        await LoadItemsAsync(SelectedLanguage.Id);
    }
}

public sealed partial class ConjugationRowViewModel : ObservableObject
{
    public string Pronoun { get; }
    public string Tense { get; }
    [ObservableProperty] private string _form = string.Empty;

    public ConjugationRowViewModel(string pronoun, string tense, string form)
    {
        Pronoun = pronoun;
        Tense = tense;
        _form = form;
    }
}
