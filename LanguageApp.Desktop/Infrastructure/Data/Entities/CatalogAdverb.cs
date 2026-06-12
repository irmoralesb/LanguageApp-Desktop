namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class CatalogAdverb
{
    public Guid Id { get; set; }
    public Guid LanguageId { get; set; }
    public string Word { get; set; } = string.Empty;
    public string? Translation { get; set; }
    public string? Category { get; set; }

    public Language Language { get; set; } = null!;
}
