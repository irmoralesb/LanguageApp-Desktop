using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class CatalogHubViewModel : LocalizedViewModelBase
{
    private readonly IShellNavigationService _navigation;

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _verbsText = string.Empty;
    [ObservableProperty] private string _nounsText = string.Empty;
    [ObservableProperty] private string _prepositionsText = string.Empty;
    [ObservableProperty] private string _phrasalVerbsText = string.Empty;
    [ObservableProperty] private string _sayingsText = string.Empty;
    [ObservableProperty] private string _idiomsText = string.Empty;
    [ObservableProperty] private string _adjectivesText = string.Empty;
    [ObservableProperty] private string _adverbsText = string.Empty;
    [ObservableProperty] private string _collocationsText = string.Empty;
    [ObservableProperty] private string _contractionsText = string.Empty;
    [ObservableProperty] private string _personalDictionaryText = string.Empty;

    public CatalogHubViewModel(IShellNavigationService navigation, ILocalizationService localization) : base(localization)
    {
        _navigation = navigation;
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("Mgmt_Catalog");
        VerbsText = L("Catalog_Verbs");
        NounsText = L("Catalog_Nouns");
        PrepositionsText = L("Catalog_Prepositions");
        PhrasalVerbsText = L("Catalog_PhrasalVerbs");
        SayingsText = L("Catalog_Sayings");
        IdiomsText = L("Catalog_Idioms");
        AdjectivesText = L("Catalog_Adjectives");
        AdverbsText = L("Catalog_Adverbs");
        CollocationsText = L("Catalog_Collocations");
        ContractionsText = L("Catalog_Contractions");
        PersonalDictionaryText = L("Catalog_PersonalDictionary");
    }

    [RelayCommand] private void NavigateVerbs() => _navigation.NavigateTo<VerbsCatalogViewModel>();
    [RelayCommand] private void NavigateNouns() => _navigation.NavigateTo<NounsCatalogViewModel>();
    [RelayCommand] private void NavigatePrepositions() => _navigation.NavigateTo<PrepositionsCatalogViewModel>();
    [RelayCommand] private void NavigatePhrasalVerbs() => _navigation.NavigateTo<PhrasalVerbsCatalogViewModel>();
    [RelayCommand] private void NavigateSayings() => _navigation.NavigateTo<SayingsCatalogViewModel>();
    [RelayCommand] private void NavigateIdioms() => _navigation.NavigateTo<IdiomsCatalogViewModel>();
    [RelayCommand] private void NavigateAdjectives() => _navigation.NavigateTo<AdjectivesCatalogViewModel>();
    [RelayCommand] private void NavigateAdverbs() => _navigation.NavigateTo<AdverbsCatalogViewModel>();
    [RelayCommand] private void NavigateCollocations() => _navigation.NavigateTo<CollocationsCatalogViewModel>();
    [RelayCommand] private void NavigateContractions() => _navigation.NavigateTo<ContractionsCatalogViewModel>();
    [RelayCommand] private void NavigatePersonalDictionary() => _navigation.NavigateTo<PersonalDictionaryViewModel>();
}
