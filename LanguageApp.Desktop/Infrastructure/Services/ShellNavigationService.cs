using LanguageApp.Desktop.Core.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageApp.Desktop.Infrastructure.Services;

public sealed class ShellNavigationService : IShellNavigationService
{
    public object? CurrentViewModel { get; private set; }
    public event EventHandler? CurrentViewModelChanged;

    private readonly IServiceProvider _serviceProvider;

    public ShellNavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<TViewModel>() where TViewModel : class
    {
        var viewModel = _serviceProvider.GetRequiredService<TViewModel>();
        NavigateTo(viewModel);
    }

    public void NavigateTo(object viewModel)
    {
        CurrentViewModel = viewModel;
        CurrentViewModelChanged?.Invoke(this, EventArgs.Empty);
    }
}
