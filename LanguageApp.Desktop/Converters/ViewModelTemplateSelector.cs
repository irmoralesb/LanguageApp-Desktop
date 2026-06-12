using System.Windows;
using System.Windows.Controls;

namespace LanguageApp.Desktop.Converters;

public sealed class ViewModelTemplateSelector : DataTemplateSelector
{
    private readonly Func<object, FrameworkElement?> _resolver;

    public ViewModelTemplateSelector(Func<object, FrameworkElement?> resolver)
    {
        _resolver = resolver;
    }

    public override DataTemplate? SelectTemplate(object item, DependencyObject container)
    {
        if (item is null) return null;

        var view = _resolver(item);
        if (view is null) return null;

        var template = new DataTemplate { VisualTree = new FrameworkElementFactory(view.GetType()) };
        return template;
    }
}
