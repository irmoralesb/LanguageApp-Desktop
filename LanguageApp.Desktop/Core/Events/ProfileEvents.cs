using MediatR;

namespace LanguageApp.Desktop.Core.Events;

public sealed record ProfileSelectedEvent(Guid ProfileId, string DisplayName, string UiCulture) : INotification;

public sealed record ProfileLanguagesChangedEvent(Guid ProfileId) : INotification;

public sealed record ProfileExercisesChangedEvent(Guid ProfileId) : INotification;

public sealed record LanguageCatalogChangedEvent : INotification;

public sealed record ExerciseCatalogChangedEvent : INotification;
