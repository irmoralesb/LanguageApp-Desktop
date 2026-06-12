using System.Windows;
using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Llm;
using LanguageApp.Desktop.Infrastructure.Security;
using LanguageApp.Desktop.Infrastructure.Services;
using LanguageApp.Desktop.Modules.English;
using LanguageApp.Desktop.Modules.English.Services;
using LanguageApp.Desktop.Modules.English.ViewModels;
using LanguageApp.Desktop.Modules.German;
using LanguageApp.Desktop.Modules.German.ViewModels;
using LanguageApp.Desktop.Modules.Management.ViewModels;
using LanguageApp.Desktop.Modules.Shell.Services;
using LanguageApp.Desktop.Modules.Shell.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageApp.Desktop;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        await InitializeDatabaseAsync(_serviceProvider);

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite($"Data Source={DatabasePaths.GetDatabasePath()}"),
            contextLifetime: ServiceLifetime.Singleton,
            optionsLifetime: ServiceLifetime.Singleton);

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(App).Assembly));

        services.AddSingleton<ICurrentProfileContext, CurrentProfileContext>();
        services.AddSingleton<ILocalizationService, LocalizationService>();
        services.AddSingleton<NavigationService>();
        services.AddSingleton<INavigationService>(sp => sp.GetRequiredService<NavigationService>());
        services.AddSingleton<ShellNavigationService>();
        services.AddSingleton<IShellNavigationService>(sp => sp.GetRequiredService<ShellNavigationService>());
        services.AddSingleton<ShellRefreshService>();
        services.AddSingleton<EnglishHubRefreshService>();
        services.AddSingleton<IApiKeyProtector, DpapiApiKeyProtector>();

        services.AddSingleton<IProfileService, ProfileService>();
        services.AddSingleton<ILlmSettingsService, LlmSettingsService>();
        services.AddSingleton<ILanguageCatalogService, LanguageCatalogService>();
        services.AddSingleton<IExerciseCatalogService, ExerciseCatalogService>();
        services.AddSingleton<IVerbCatalogService, VerbCatalogService>();
        services.AddSingleton<INounCatalogService, NounCatalogService>();
        services.AddSingleton<IPrepositionCatalogService, PrepositionCatalogService>();
        services.AddSingleton<IPhrasalVerbCatalogService, PhrasalVerbCatalogService>();
        services.AddSingleton<ISayingCatalogService, SayingCatalogService>();
        services.AddSingleton<IIdiomCatalogService, IdiomCatalogService>();
        services.AddSingleton<IAdjectiveCatalogService, AdjectiveCatalogService>();
        services.AddSingleton<IAdverbCatalogService, AdverbCatalogService>();
        services.AddSingleton<ICollocationCatalogService, CollocationCatalogService>();
        services.AddSingleton<IContractionCatalogService, ContractionCatalogService>();
        services.AddSingleton<IProfileDictionaryService, ProfileDictionaryService>();
        services.AddSingleton<IChatClientFactory, ChatClientFactory>();
        services.AddSingleton<ILlmExerciseService, LlmExerciseService>();

        services.AddSingleton<ILanguageModule, EnglishModule>();
        services.AddSingleton<ILanguageModule, GermanModule>();

        RegisterViewModels(services);
        RegisterViews(services);

        services.AddSingleton<MainWindow>();
    }

    private static void RegisterViewModels(IServiceCollection services)
    {
        services.AddTransient<WelcomeViewModel>();
        services.AddTransient<MainShellViewModel>();
        services.AddTransient<ManagementHubViewModel>();
        services.AddTransient<ProfilesManagementViewModel>();
        services.AddTransient<LlmSettingsViewModel>();
        services.AddTransient<LanguageCatalogViewModel>();
        services.AddTransient<MyLanguagesViewModel>();
        services.AddTransient<ExerciseCatalogViewModel>();
        services.AddTransient<MyExercisesViewModel>();
        services.AddTransient<CatalogHubViewModel>();
        services.AddTransient<VerbsCatalogViewModel>();
        services.AddTransient<NounsCatalogViewModel>();
        services.AddTransient<PrepositionsCatalogViewModel>();
        services.AddTransient<PhrasalVerbsCatalogViewModel>();
        services.AddTransient<SayingsCatalogViewModel>();
        services.AddTransient<IdiomsCatalogViewModel>();
        services.AddTransient<AdjectivesCatalogViewModel>();
        services.AddTransient<AdverbsCatalogViewModel>();
        services.AddTransient<CollocationsCatalogViewModel>();
        services.AddTransient<ContractionsCatalogViewModel>();
        services.AddTransient<PersonalDictionaryViewModel>();
        services.AddTransient<EnglishExerciseHubViewModel>();
        services.AddTransient<PrepositionsExerciseViewModel>();
        services.AddTransient<ExercisePlaceholderViewModel>();
        services.AddTransient<GermanExerciseHubViewModel>();
    }

    private static void RegisterViews(IServiceCollection services)
    {
        services.AddTransient<Modules.Shell.Views.WelcomeView>();
        services.AddTransient<Modules.Shell.Views.MainShellView>();
        services.AddTransient<Modules.Management.Views.ManagementHubView>();
        services.AddTransient<Modules.Management.Views.ProfilesManagementView>();
        services.AddTransient<Modules.Management.Views.LlmSettingsView>();
        services.AddTransient<Modules.Management.Views.LanguageCatalogView>();
        services.AddTransient<Modules.Management.Views.MyLanguagesView>();
        services.AddTransient<Modules.Management.Views.ExerciseCatalogView>();
        services.AddTransient<Modules.Management.Views.MyExercisesView>();
        services.AddTransient<Modules.Management.Views.CatalogHubView>();
        services.AddTransient<Modules.Management.Views.VerbsCatalogView>();
        services.AddTransient<Modules.Management.Views.NounsCatalogView>();
        services.AddTransient<Modules.Management.Views.PrepositionsCatalogView>();
        services.AddTransient<Modules.Management.Views.PhrasalVerbsCatalogView>();
        services.AddTransient<Modules.Management.Views.SayingsCatalogView>();
        services.AddTransient<Modules.Management.Views.IdiomsCatalogView>();
        services.AddTransient<Modules.Management.Views.AdjectivesCatalogView>();
        services.AddTransient<Modules.Management.Views.AdverbsCatalogView>();
        services.AddTransient<Modules.Management.Views.CollocationsCatalogView>();
        services.AddTransient<Modules.Management.Views.ContractionsCatalogView>();
        services.AddTransient<Modules.Management.Views.PersonalDictionaryView>();
        services.AddTransient<Modules.English.Views.EnglishExerciseHubView>();
        services.AddTransient<Modules.English.Views.PrepositionsExerciseView>();
        services.AddTransient<Modules.English.Views.ExercisePlaceholderView>();
        services.AddTransient<Modules.German.Views.GermanExerciseHubView>();
    }

    private static async Task InitializeDatabaseAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await DatabaseInitializer.InitializeAsync(db);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}
