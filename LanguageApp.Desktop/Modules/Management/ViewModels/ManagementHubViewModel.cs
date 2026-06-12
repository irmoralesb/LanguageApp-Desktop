using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class ManagementHubViewModel : LocalizedViewModelBase
{
    private readonly IShellNavigationService _navigation;

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _profilesText = string.Empty;
    [ObservableProperty] private string _llmText = string.Empty;
    [ObservableProperty] private string _languageCatalogText = string.Empty;
    [ObservableProperty] private string _myLanguagesText = string.Empty;
    [ObservableProperty] private string _exerciseCatalogText = string.Empty;
    [ObservableProperty] private string _myExercisesText = string.Empty;
    [ObservableProperty] private string _catalogText = string.Empty;

    public ManagementHubViewModel(IShellNavigationService navigation, ILocalizationService localization) : base(localization)
    {
        _navigation = navigation;
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("Shell_Management");
        ProfilesText = L("Mgmt_Profiles");
        LlmText = L("Mgmt_LlmSettings");
        LanguageCatalogText = L("Mgmt_LanguageCatalog");
        MyLanguagesText = L("Mgmt_MyLanguages");
        ExerciseCatalogText = L("Mgmt_ExerciseCatalog");
        MyExercisesText = L("Mgmt_MyExercises");
        CatalogText = L("Mgmt_Catalog");
    }

    [RelayCommand] private void NavigateProfiles() => _navigation.NavigateTo<ProfilesManagementViewModel>();
    [RelayCommand] private void NavigateLlm() => _navigation.NavigateTo<LlmSettingsViewModel>();
    [RelayCommand] private void NavigateLanguageCatalog() => _navigation.NavigateTo<LanguageCatalogViewModel>();
    [RelayCommand] private void NavigateMyLanguages() => _navigation.NavigateTo<MyLanguagesViewModel>();
    [RelayCommand] private void NavigateExerciseCatalog() => _navigation.NavigateTo<ExerciseCatalogViewModel>();
    [RelayCommand] private void NavigateMyExercises() => _navigation.NavigateTo<MyExercisesViewModel>();
    [RelayCommand] private void NavigateCatalog() => _navigation.NavigateTo<CatalogHubViewModel>();
}
