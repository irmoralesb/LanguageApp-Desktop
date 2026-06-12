using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class ProfilesManagementViewModel : LocalizedViewModelBase
{
    private readonly IProfileService _profileService;
    private readonly ICurrentProfileContext _profileContext;

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _saveText = string.Empty;
    [ObservableProperty] private string _deleteText = string.Empty;
    [ObservableProperty] private string _uiLanguageLabel = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private Profile? _selectedProfile;
    [ObservableProperty] private string _editName = string.Empty;
    [ObservableProperty] private string _selectedUiCulture = "en";

    public ObservableCollection<Profile> Profiles { get; } = [];
    public ObservableCollection<string> UiCultureOptions { get; } = ["en", "es"];

    public ProfilesManagementViewModel(
        IProfileService profileService,
        ICurrentProfileContext profileContext,
        ILocalizationService localization) : base(localization)
    {
        _profileService = profileService;
        _profileContext = profileContext;
        _ = LoadAsync();
    }

    partial void OnSelectedProfileChanged(Profile? value)
    {
        if (value is null) return;
        EditName = value.DisplayName;
        SelectedUiCulture = value.UiCulture;
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("Mgmt_Profiles");
        SaveText = L("Mgmt_Save");
        DeleteText = L("Mgmt_Delete");
        UiLanguageLabel = L("Mgmt_UiLanguage");
    }

    private async Task LoadAsync()
    {
        var profiles = await _profileService.GetAllAsync();
        Profiles.Clear();
        foreach (var profile in profiles)
            Profiles.Add(profile);
        SelectedProfile = Profiles.FirstOrDefault(p => p.Id == _profileContext.ProfileId) ?? Profiles.FirstOrDefault();
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (SelectedProfile is null) return;
        await _profileService.UpdateAsync(SelectedProfile.Id, EditName, SelectedUiCulture);
        StatusMessage = L("Mgmt_Status_Saved");
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedProfile is null) return;
        await _profileService.DeleteAsync(SelectedProfile.Id);
        StatusMessage = string.Empty;
        await LoadAsync();
    }
}
