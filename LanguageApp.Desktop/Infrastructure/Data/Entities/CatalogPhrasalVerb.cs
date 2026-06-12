namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class CatalogPhrasalVerb
{
    public Guid Id { get; set; }
    public Guid LanguageId { get; set; }
    public string Verb { get; set; } = string.Empty;
    public string Particle { get; set; } = string.Empty;
    public string Meaning { get; set; } = string.Empty;
    public string? Example { get; set; }

    public Language Language { get; set; } = null!;
}
