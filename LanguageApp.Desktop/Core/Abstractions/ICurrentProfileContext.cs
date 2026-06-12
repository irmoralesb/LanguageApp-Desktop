namespace LanguageApp.Desktop.Core.Abstractions;

public interface ICurrentProfileContext
{
    Guid? ProfileId { get; }
    string? DisplayName { get; }
    string UiCulture { get; }
    bool HasProfile { get; }
    void SetProfile(Guid profileId, string displayName, string uiCulture);
    void Clear();
}
