namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class ProfileDictionaryWord
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public Guid LanguageId { get; set; }
    public string Word { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public Profile Profile { get; set; } = null!;
    public Language Language { get; set; } = null!;
}
