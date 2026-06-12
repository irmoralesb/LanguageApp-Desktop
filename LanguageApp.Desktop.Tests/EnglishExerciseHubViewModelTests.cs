using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using LanguageApp.Desktop.Modules.English.Services;
using LanguageApp.Desktop.Modules.English.ViewModels;
using Moq;

namespace LanguageApp.Desktop.Tests;

public sealed class EnglishExerciseHubViewModelTests
{
    [Fact]
    public async Task LoadAsync_FiltersToEnglishModuleExercises()
    {
        var profileId = Guid.NewGuid();
        var profileContext = new Mock<ICurrentProfileContext>();
        profileContext.Setup(p => p.ProfileId).Returns(profileId);

        var exercises = new List<ExerciseDefinition>
        {
            new() { Id = Guid.NewGuid(), Key = "prepositions", ModuleKey = "english", NameResourceKey = "Exercise_Prepositions", DescriptionResourceKey = "Exercise_Prepositions_Desc", IsEnabled = true, SortOrder = 1 },
            new() { Id = Guid.NewGuid(), Key = "nouns", ModuleKey = "german", NameResourceKey = "Shell_German", DescriptionResourceKey = "Shell_German", IsEnabled = true, SortOrder = 1 }
        };

        var catalog = new Mock<IExerciseCatalogService>();
        catalog.Setup(s => s.GetProfileExercisesAsync(profileId, "english", It.IsAny<CancellationToken>()))
            .ReturnsAsync(exercises.Where(e => e.ModuleKey == "english").ToList());

        var navigation = new Mock<IShellNavigationService>();
        var localization = new Mock<ILocalizationService>();
        localization.Setup(l => l.GetString(It.IsAny<string>())).Returns((string key) => key);

        var vm = new EnglishExerciseHubViewModel(
            profileContext.Object,
            catalog.Object,
            navigation.Object,
            new EnglishHubRefreshService(),
            localization.Object);

        await Task.Delay(100);

        Assert.Single(vm.Exercises);
        Assert.Equal("prepositions", vm.Exercises[0].Key);
    }
}
