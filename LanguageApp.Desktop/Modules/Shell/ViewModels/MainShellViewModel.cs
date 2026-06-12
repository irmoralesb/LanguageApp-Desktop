using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Modules.Management.ViewModels;
using LanguageApp.Desktop.Modules.Shell.Services;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.Shell.ViewModels;

public sealed partial class MainShellViewModel : LocalizedViewModelBase
{
    private readonly ICurrentProfileContext _profileContext;
    private readonly INavigationService _appNavigation;
    private readonly IShellNavigationService _shellNavigation;
    private readonly ILanguageCatalogService _languageCatalogService;
    private readonly IEnumerable<ILanguageModule> _languageModules;

    [ObservableProperty] private string _profileName = string.Empty;
    [ObservableProperty] private string _managementText = string.Empty;
    [ObservableProperty] private string _switchProfileText = string.Empty;
    [ObservableProperty] private object? _currentContent;

    public ObservableCollection<LanguageNavItem> LanguageNavItems { get; } = [];

    public MainShellViewModel(
        ICurrentProfileContext profileContext,
        INavigationService appNavigation,
        IShellNavigationService shellNavigation,
        ILanguageCatalogService languageCatalogService,
        IEnumerable<ILanguageModule> languageModules,
        ShellRefreshService shellRefreshService,
        ILocalizationService localization) : base(localization)
    {
        _profileContext = profileContext;
        _appNavigation = appNavigation;
        _shellNavigation = shellNavigation;
        _languageCatalogService = languageCatalogService;
        _languageModules = languageModules;

        shellRefreshService.LanguageNavRefreshRequested += (_, _) => _ = RefreshLanguageNavAsync();
        _shellNavigation.CurrentViewModelChanged += (_, _) => CurrentContent = _shellNavigation.CurrentViewModel;

        ProfileName = _profileContext.DisplayName ?? string.Empty;
        _ = RefreshLanguageNavAsync();
        _shellNavigation.NavigateTo<ManagementHubViewModel>();
        CurrentContent = _shellNavigation.CurrentViewModel;
    }

    protected override void RefreshLocalizedStrings()
    {
        ManagementText = L("Shell_Management");
        SwitchProfileText = L("Shell_SwitchProfile");
        _ = RefreshLanguageNavAsync();
    }

    private async Task RefreshLanguageNavAsync()
    {
        if (!_profileContext.ProfileId.HasValue) return;

        var profileLanguages = await _languageCatalogService.GetProfileLanguagesAsync(_profileContext.ProfileId.Value);
        LanguageNavItems.Clear();

        foreach (var module in _languageModules)
        {
            var language = profileLanguages.FirstOrDefault(l => l.ModuleKey == module.ModuleKey && l.IsEnabled);
            if (language is null) continue;

            LanguageNavItems.Add(new LanguageNavItem
            {
                ModuleKey = module.ModuleKey,
                DisplayName = L(module.DisplayNameResourceKey),
                HubViewModelType = module.HubViewModelType
            });
        }
    }

    [RelayCommand]
    private void NavigateToManagement() => _shellNavigation.NavigateTo<ManagementHubViewModel>();

    [RelayCommand]
    private void NavigateToLanguage(LanguageNavItem item)
    {
        if (item.HubViewModelType is null) return;
        var method = typeof(IShellNavigationService).GetMethod(nameof(IShellNavigationService.NavigateTo))!
            .MakeGenericMethod(item.HubViewModelType);
        method.Invoke(_shellNavigation, null);
    }

    [RelayCommand]
    private void SwitchProfile()
    {
        _profileContext.Clear();
        _appNavigation.NavigateToRoot<WelcomeViewModel>();
    }

}

public sealed class LanguageNavItem
{
    public string ModuleKey { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public Type? HubViewModelType { get; init; }
}
