namespace LanguageApp.Desktop.Core.Localization;

public interface ILocalizationService
{
    string CurrentCulture { get; }
    event EventHandler? CultureChanged;
    void SetCulture(string cultureCode);
    string GetString(string key);
}
