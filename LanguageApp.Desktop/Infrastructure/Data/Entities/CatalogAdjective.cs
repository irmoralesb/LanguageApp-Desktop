namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class CatalogAdjective
{
    public Guid Id { get; set; }
    public Guid LanguageId { get; set; }
    public string Word { get; set; } = string.Empty;
    public string? ComparativeForm { get; set; }
    public string? SuperlativeForm { get; set; }
    public string? Translation { get; set; }

    public Language Language { get; set; } = null!;
}
