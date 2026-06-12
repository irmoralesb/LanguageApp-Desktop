namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class CatalogSaying
{
    public Guid Id { get; set; }
    public Guid LanguageId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? Meaning { get; set; }

    public Language Language { get; set; } = null!;
}
