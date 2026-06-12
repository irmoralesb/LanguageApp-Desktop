using LanguageApp.Desktop.Core.Events;
using MediatR;

namespace LanguageApp.Desktop.Modules.English.Services;

public sealed class EnglishNotificationHandlers :
    INotificationHandler<ProfileExercisesChangedEvent>,
    INotificationHandler<ExerciseCatalogChangedEvent>
{
    private readonly EnglishHubRefreshService _refreshService;

    public EnglishNotificationHandlers(EnglishHubRefreshService refreshService)
    {
        _refreshService = refreshService;
    }

    public Task Handle(ProfileExercisesChangedEvent notification, CancellationToken cancellationToken)
    {
        _refreshService.RequestExercisesRefresh();
        return Task.CompletedTask;
    }

    public Task Handle(ExerciseCatalogChangedEvent notification, CancellationToken cancellationToken)
    {
        _refreshService.RequestExercisesRefresh();
        return Task.CompletedTask;
    }
}
