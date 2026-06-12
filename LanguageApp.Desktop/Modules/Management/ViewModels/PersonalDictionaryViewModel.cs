using System.Collections.ObjectModel;
using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class PersonalDictionaryViewModel : CatalogCrudViewModelBase
{
    private readonly IProfileDictionaryService _service;
    private readonly ICurrentProfileContext _profileContext;

    [ObservableProperty] private ProfileDictionaryWord? _selectedWord;
    [ObservableProperty] private string _editWord = string.Empty;
    [ObservableProperty] private string _editNotes = string.Empty;

    public ObservableCollection<ProfileDictionaryWord> Words { get; } = [];

    public PersonalDictionaryViewModel(
        IProfileDictionaryService service,
        ILanguageCatalogService languageCatalogService,
        ICurrentProfileContext profileContext,
        ILocalizationService localization) : base(languageCatalogService, localization)
    {
        _service = service;
        _profileContext = profileContext;
    }

    protected override void RefreshTitle() => Title = L("Catalog_PersonalDictionary");

    partial void OnSelectedWordChanged(ProfileDictionaryWord? value)
    {
        if (value is null) return;
        EditWord = value.Word;
        EditNotes = value.Notes ?? string.Empty;
    }

    protected override async Task LoadItemsAsync(Guid languageId)
    {
        Words.Clear();
        if (_profileContext.ProfileId is not Guid profileId) return;
        foreach (var word in await _service.GetByProfileAndLanguageAsync(profileId, languageId))
            Words.Add(word);
        SelectedWord = Words.FirstOrDefault();
    }

    [RelayCommand] private void Add()
    {
        SelectedWord = null;
        EditWord = string.Empty;
        EditNotes = string.Empty;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (SelectedLanguage is null || _profileContext.ProfileId is not Guid profileId || string.IsNullOrWhiteSpace(EditWord)) return;
        if (SelectedWord is null)
        {
            await _service.CreateAsync(new ProfileDictionaryWord
            {
                ProfileId = profileId,
                LanguageId = SelectedLanguage.Id,
                Word = EditWord.Trim(),
                Notes = string.IsNullOrWhiteSpace(EditNotes) ? null : EditNotes.Trim()
            });
        }
        else
        {
            SelectedWord.Word = EditWord.Trim();
            SelectedWord.Notes = string.IsNullOrWhiteSpace(EditNotes) ? null : EditNotes.Trim();
            await _service.UpdateAsync(SelectedWord);
        }
        SetStatusSaved();
        await LoadItemsAsync(SelectedLanguage.Id);
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedWord is null || SelectedLanguage is null) return;
        await _service.DeleteAsync(SelectedWord.Id);
        StatusMessage = string.Empty;
        await LoadItemsAsync(SelectedLanguage.Id);
    }
}
