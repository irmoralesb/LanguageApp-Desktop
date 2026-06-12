using LanguageApp.Desktop.Core.Localization;

namespace LanguageApp.Desktop.ViewModels;

public abstract class LocalizedViewModelBase : ViewModelBase
{
    private readonly ILocalizationService _localization;

    protected LocalizedViewModelBase(ILocalizationService localization)
    {
        _localization = localization;
        _localization.CultureChanged += (_, _) => RefreshLocalizedStrings();
        RefreshLocalizedStrings();
    }

    protected string L(string key) => _localization.GetString(key);

    protected virtual void RefreshLocalizedStrings()
    {
    }
}
