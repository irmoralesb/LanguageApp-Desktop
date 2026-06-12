using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.German.ViewModels;

public sealed partial class GermanExerciseHubViewModel : LocalizedViewModelBase
{
    [ObservableProperty] private string _title = string.Empty;

    public GermanExerciseHubViewModel(ILocalizationService localization) : base(localization)
    {
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("Shell_German");
    }
}
