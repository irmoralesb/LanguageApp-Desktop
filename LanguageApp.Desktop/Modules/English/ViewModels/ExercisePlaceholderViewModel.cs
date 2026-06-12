using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.English.ViewModels;

public sealed partial class ExercisePlaceholderViewModel : LocalizedViewModelBase
{
    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _message = string.Empty;

    public ExercisePlaceholderViewModel(ILocalizationService localization) : base(localization)
    {
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("English_Placeholder_Title");
        Message = L("English_Placeholder_Message");
    }
}
