namespace LanguageApp.Desktop.Core.Abstractions;

public interface ILanguageModule
{
    string ModuleKey { get; }
    string DisplayNameResourceKey { get; }
    Type HubViewModelType { get; }
}
