namespace LanguageApp.Desktop.Infrastructure.Data.Entities;

public sealed class ProfileExercise
{
    public Guid ProfileId { get; set; }
    public Guid ExerciseDefinitionId { get; set; }

    public Profile Profile { get; set; } = null!;
    public ExerciseDefinition ExerciseDefinition { get; set; } = null!;
}
