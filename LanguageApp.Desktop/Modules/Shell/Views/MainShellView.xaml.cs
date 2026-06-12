using System.Windows.Controls;
using LanguageApp.Desktop.Infrastructure.Services;
using LanguageApp.Desktop.Modules.Shell.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageApp.Desktop.Modules.Shell.Views;

public partial class MainShellView : UserControl
{
    private readonly IServiceProvider _serviceProvider;

    public MainShellView(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is MainShellViewModel oldVm)
            oldVm.PropertyChanged -= OnShellPropertyChanged;

        if (e.NewValue is MainShellViewModel newVm)
        {
            newVm.PropertyChanged += OnShellPropertyChanged;
            UpdateContent(newVm.CurrentContent);
        }
    }

    private void OnShellPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainShellViewModel.CurrentContent) && DataContext is MainShellViewModel vm)
            UpdateContent(vm.CurrentContent);
    }

    private void UpdateContent(object? viewModel)
    {
        ContentHost.Content = viewModel is null ? null : ViewLocator.Resolve(viewModel, _serviceProvider);
    }
}
