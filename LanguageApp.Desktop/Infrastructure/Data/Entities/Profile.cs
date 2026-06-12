namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class Profile
{
    public Guid Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string UiCulture { get; set; } = "en";
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUsedAt { get; set; }

    public ProfileLlmSettings? LlmSettings { get; set; }
    public ICollection<ProfileLanguage> ProfileLanguages { get; set; } = [];
    public ICollection<ProfileExercise> ProfileExercises { get; set; } = [];
}
