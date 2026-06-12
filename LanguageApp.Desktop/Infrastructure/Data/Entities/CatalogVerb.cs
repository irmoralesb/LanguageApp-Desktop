namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class CatalogVerb
{
    public Guid Id { get; set; }
    public Guid LanguageId { get; set; }
    public string Infinitive { get; set; } = string.Empty;
    public string? Translation { get; set; }
    public string? Notes { get; set; }

    public Language Language { get; set; } = null!;
    public ICollection<CatalogVerbConjugation> Conjugations { get; set; } = [];
}
