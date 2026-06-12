using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.Shell.ViewModels;

public sealed partial class WelcomeViewModel : LocalizedViewModelBase
{
    private readonly IProfileService _profileService;
    private readonly INavigationService _navigation;

    [ObservableProperty] private string _newProfileName = string.Empty;
    [ObservableProperty] private Profile? _selectedProfile;
    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _subtitle = string.Empty;
    [ObservableProperty] private string _noProfilesText = string.Empty;
    [ObservableProperty] private string _createProfileText = string.Empty;
    [ObservableProperty] private string _profileNameLabel = string.Empty;
    [ObservableProperty] private string _continueText = string.Empty;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private bool _hasProfiles;

    public ObservableCollection<Profile> Profiles { get; } = [];

    partial void OnSelectedProfileChanged(Profile? value) => ContinueCommand.NotifyCanExecuteChanged();

    public WelcomeViewModel(
        IProfileService profileService,
        INavigationService navigation,
        ILocalizationService localization) : base(localization)
    {
        _profileService = profileService;
        _navigation = navigation;
        _ = LoadAsync();
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("Welcome_Title");
        Subtitle = L("Welcome_Subtitle");
        NoProfilesText = L("Welcome_NoProfiles");
        CreateProfileText = L("Welcome_CreateProfile");
        ProfileNameLabel = L("Welcome_ProfileName");
        ContinueText = L("Welcome_Select");
    }

    private async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var profiles = await _profileService.GetAllAsync();
            Profiles.Clear();
            foreach (var profile in profiles)
                Profiles.Add(profile);
            HasProfiles = Profiles.Count > 0;
            SelectedProfile = Profiles.FirstOrDefault();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CreateProfileAsync()
    {
        if (string.IsNullOrWhiteSpace(NewProfileName)) return;

        IsBusy = true;
        try
        {
            var profile = await _profileService.CreateAsync(NewProfileName);
            Profiles.Insert(0, profile);
            HasProfiles = true;
            SelectedProfile = profile;
            NewProfileName = string.Empty;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanContinue() => SelectedProfile is not null;

    [RelayCommand(CanExecute = nameof(CanContinue))]
    private async Task ContinueAsync()
    {
        if (SelectedProfile is null) return;

        IsBusy = true;
        try
        {
            await _profileService.SelectProfileAsync(SelectedProfile.Id);
            _navigation.NavigateTo<MainShellViewModel>();
        }
        finally
        {
            IsBusy = false;
        }
    }
}
