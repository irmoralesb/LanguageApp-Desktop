namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class ExerciseDefinition
{
    public Guid Id { get; set; }
    public string ModuleKey { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string NameResourceKey { get; set; } = string.Empty;
    public string DescriptionResourceKey { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public int SortOrder { get; set; }

    public ICollection<ProfileExercise> ProfileExercises { get; set; } = [];
}
