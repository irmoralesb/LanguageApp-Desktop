using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Modules.English.ViewModels;

namespace LanguageApp.Desktop.Modules.English;

public sealed class EnglishModule : ILanguageModule
{
    public string ModuleKey => "english";
    public string DisplayNameResourceKey => "Shell_English";
    public Type HubViewModelType => typeof(EnglishExerciseHubViewModel);
}
