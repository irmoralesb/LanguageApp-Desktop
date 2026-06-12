namespace LanguageApp.Desktop.Core.Abstractions;

public interface IShellNavigationService
{
    object? CurrentViewModel { get; }
    event EventHandler? CurrentViewModelChanged;
    void NavigateTo<TViewModel>() where TViewModel : class;
    void NavigateTo(object viewModel);
}
