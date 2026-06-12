using LanguageApp.Desktop.Core.Events;
using MediatR;

namespace LanguageApp.Desktop.Modules.Shell.Services;

public sealed class ShellNotificationHandlers :
    INotificationHandler<ProfileLanguagesChangedEvent>,
    INotificationHandler<LanguageCatalogChangedEvent>
{
    private readonly ShellRefreshService _refreshService;

    public ShellNotificationHandlers(ShellRefreshService refreshService)
    {
        _refreshService = refreshService;
    }

    public Task Handle(ProfileLanguagesChangedEvent notification, CancellationToken cancellationToken)
    {
        _refreshService.RequestLanguageNavRefresh();
        return Task.CompletedTask;
    }

    public Task Handle(LanguageCatalogChangedEvent notification, CancellationToken cancellationToken)
    {
        _refreshService.RequestLanguageNavRefresh();
        return Task.CompletedTask;
    }
}
