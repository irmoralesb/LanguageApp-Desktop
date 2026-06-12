using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Modules.German.ViewModels;

namespace LanguageApp.Desktop.Modules.German;

public sealed class GermanModule : ILanguageModule
{
    public string ModuleKey => "german";
    public string DisplayNameResourceKey => "Shell_German";
    public Type HubViewModelType => typeof(GermanExerciseHubViewModel);
}
