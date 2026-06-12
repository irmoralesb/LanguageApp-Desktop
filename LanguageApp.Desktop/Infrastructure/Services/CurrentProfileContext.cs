using LanguageApp.Desktop.Core.Abstractions;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class CurrentProfileContext : ICurrentProfileContext
{
    public Guid? ProfileId { get; private set; }
    public string? DisplayName { get; private set; }
    public string UiCulture { get; private set; } = "en";
    public bool HasProfile => ProfileId.HasValue;

    public void SetProfile(Guid profileId, string displayName, string uiCulture)
    {
        ProfileId = profileId;
        DisplayName = displayName;
        UiCulture = uiCulture;
    }

    public void Clear()
    {
        ProfileId = null;
        DisplayName = null;
        UiCulture = "en";
    }
}
