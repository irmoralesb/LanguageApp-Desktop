namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class ProfileLanguage
{
    public Guid ProfileId { get; set; }
    public Guid LanguageId { get; set; }

    public Profile Profile { get; set; } = null!;
    public Language Language { get; set; } = null!;
}
