namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class CatalogSeedHistory
{
    public string ScriptName { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; }
}
