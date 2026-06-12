namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class CatalogCollocation
{
    public Guid Id { get; set; }
    public Guid LanguageId { get; set; }
    public string Phrase { get; set; } = string.Empty;
    public string? Meaning { get; set; }
    public string? Example { get; set; }

    public Language Language { get; set; } = null!;
}
