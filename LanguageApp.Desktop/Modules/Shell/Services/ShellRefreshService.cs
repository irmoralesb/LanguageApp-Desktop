namespace LanguageApp.Desktop.Modules.Shell.Services;

public sealed class ShellRefreshService
{
    public event EventHandler? LanguageNavRefreshRequested;

    public void RequestLanguageNavRefresh() => LanguageNavRefreshRequested?.Invoke(this, EventArgs.Empty);
}
