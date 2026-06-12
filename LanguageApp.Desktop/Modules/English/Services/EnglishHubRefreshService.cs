namespace LanguageApp.Desktop.Modules.English.Services;

public sealed class EnglishHubRefreshService
{
    public event EventHandler? ExercisesRefreshRequested;

    public void RequestExercisesRefresh() => ExercisesRefreshRequested?.Invoke(this, EventArgs.Empty);
}
