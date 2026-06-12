namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class Language
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ModuleKey { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }

    public ICollection<ProfileLanguage> ProfileLanguages { get; set; } = [];
}
