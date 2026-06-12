using System.Windows;
using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Infrastructure.Services;
using LanguageApp.Desktop.Modules.Shell.ViewModels;

namespace LanguageApp.Desktop;

public partial class MainWindow : Window
{
    private readonly INavigationService _navigation;
    private readonly IServiceProvider _serviceProvider;

    public MainWindow(INavigationService navigation, IServiceProvider serviceProvider)
    {
        _navigation = navigation;
        _serviceProvider = serviceProvider;
        InitializeComponent();

        _navigation.CurrentViewModelChanged += OnNavigationChanged;
        _navigation.NavigateTo<WelcomeViewModel>();
    }

    private void OnNavigationChanged(object? sender, EventArgs e)
    {
        RootContent.Content = _navigation.CurrentViewModel is null
            ? null
            : ViewLocator.Resolve(_navigation.CurrentViewModel, _serviceProvider);
    }
}
