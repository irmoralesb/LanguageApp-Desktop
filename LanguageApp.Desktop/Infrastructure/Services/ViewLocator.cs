using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageApp.Desktop.Infrastructure.Services;

public static class ViewLocator
{
    public static FrameworkElement? Resolve(object viewModel, IServiceProvider serviceProvider)
    {
        var viewModelType = viewModel.GetType();
        var viewTypeName = viewModelType.FullName!
            .Replace(".ViewModels.", ".Views.")
            .Replace("ViewModel", "View");

        var viewType = viewModelType.Assembly.GetType(viewTypeName);
        if (viewType is null) return null;

        if (ActivatorUtilities.CreateInstance(serviceProvider, viewType) is FrameworkElement view)
        {
            if (view.DataContext is null)
                view.DataContext = viewModel;
            return view;
        }

        return null;
    }
}
