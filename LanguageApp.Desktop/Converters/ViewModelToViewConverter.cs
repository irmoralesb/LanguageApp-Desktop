using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LanguageApp.Desktop.Converters;

public sealed class ViewModelToViewConverter : IValueConverter
{
    private readonly IServiceProvider _serviceProvider;

    public ViewModelToViewConverter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null) return null;

        var viewTypeName = value.GetType().FullName!
            .Replace(".ViewModels.", ".Views.")
            .Replace("ViewModel", "View");

        var viewType = Type.GetType(viewTypeName);
        if (viewType is null) return null;

        if (_serviceProvider.GetService(viewType) is FrameworkElement view)
        {
            view.DataContext = value;
            return view;
        }

        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
