namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class CatalogNoun
{
    public Guid Id { get; set; }
    public Guid LanguageId { get; set; }
    public string Word { get; set; } = string.Empty;
    public string? PluralForm { get; set; }
    public string? Translation { get; set; }
    public int? FrequencyRank { get; set; }

    public Language Language { get; set; } = null!;
}
