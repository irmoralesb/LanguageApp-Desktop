using System.Globalization;
using System.Resources;
using LanguageApp.Desktop.Resources;

namespace LanguageApp.Desktop.Core.Localization;

public sealed class LocalizationService : ILocalizationService
{
    private readonly ResourceManager _resourceManager = Strings.ResourceManager;
    private CultureInfo _culture = CultureInfo.GetCultureInfo("en");

    public string CurrentCulture => _culture.TwoLetterISOLanguageName;
    public event EventHandler? CultureChanged;

    public void SetCulture(string cultureCode)
    {
        _culture = CultureInfo.GetCultureInfo(cultureCode);
        CultureInfo.CurrentUICulture = _culture;
        CultureInfo.DefaultThreadCurrentUICulture = _culture;
        CultureChanged?.Invoke(this, EventArgs.Empty);
    }

    public string GetString(string key)
    {
        return _resourceManager.GetString(key, _culture) ?? key;
    }
}
