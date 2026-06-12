namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class CatalogContraction
{
    public Guid Id { get; set; }
    public Guid LanguageId { get; set; }
    public string Contraction { get; set; } = string.Empty;
    public string FullForm { get; set; } = string.Empty;
    public string? Example { get; set; }

    public Language Language { get; set; } = null!;
}
