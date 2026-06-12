namespace LanguageApp.Desktop.Core.Abstractions;

public interface INavigationService
{
    object? CurrentViewModel { get; }
    event EventHandler? CurrentViewModelChanged;
    void NavigateTo<TViewModel>() where TViewModel : class;
    void NavigateToRoot<TViewModel>() where TViewModel : class;
    void NavigateTo(object viewModel);
}
