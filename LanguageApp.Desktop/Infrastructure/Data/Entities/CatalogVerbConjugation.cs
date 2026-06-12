namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class CatalogVerbConjugation
{
    public Guid Id { get; set; }
    public Guid VerbId { get; set; }
    public string Tense { get; set; } = string.Empty;
    public string Pronoun { get; set; } = string.Empty;
    public string Form { get; set; } = string.Empty;

    public CatalogVerb Verb { get; set; } = null!;
}
