using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using LanguageApp.Desktop.Modules.Shell.ViewModels;
using Moq;

namespace LanguageApp.Desktop.Tests;

public sealed class WelcomeViewModelTests
{
    [Fact]
    public void ContinueCommand_IsDisabled_WhenNoProfileSelected()
    {
        var profileService = new Mock<IProfileService>();
        profileService.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Profile>());

        var navigation = new Mock<INavigationService>();
        var localization = new Mock<ILocalizationService>();
        localization.Setup(l => l.GetString(It.IsAny<string>())).Returns((string key) => key);

        var vm = new WelcomeViewModel(profileService.Object, navigation.Object, localization.Object);

        Assert.False(vm.ContinueCommand.CanExecute(null));
    }

    [Fact]
    public async Task ContinueCommand_IsEnabled_WhenProfileSelected()
    {
        var profile = new Profile { Id = Guid.NewGuid(), DisplayName = "Alice" };

        var profileService = new Mock<IProfileService>();
        profileService.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { profile });

        var navigation = new Mock<INavigationService>();
        var localization = new Mock<ILocalizationService>();
        localization.Setup(l => l.GetString(It.IsAny<string>())).Returns((string key) => key);

        var vm = new WelcomeViewModel(profileService.Object, navigation.Object, localization.Object);

        await Task.Delay(100);
        vm.SelectedProfile = profile;

        Assert.True(vm.ContinueCommand.CanExecute(null));
    }
}
