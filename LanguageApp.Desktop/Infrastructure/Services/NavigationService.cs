using LanguageApp.Desktop.Core.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class NavigationService : INavigationService
{
    public object? CurrentViewModel { get; private set; }
    public event EventHandler? CurrentViewModelChanged;

    private readonly IServiceProvider _serviceProvider;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<TViewModel>() where TViewModel : class
    {
        var viewModel = _serviceProvider.GetRequiredService<TViewModel>();
        NavigateTo(viewModel);
    }

    public void NavigateToRoot<TViewModel>() where TViewModel : class
    {
        NavigateTo<TViewModel>();
    }

    public void NavigateTo(object viewModel)
    {
        CurrentViewModel = viewModel;
        CurrentViewModelChanged?.Invoke(this, EventArgs.Empty);
    }
}
