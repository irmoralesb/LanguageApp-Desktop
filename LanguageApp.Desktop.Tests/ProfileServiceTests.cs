using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Services;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace LanguageApp.Desktop.Tests;

public sealed class ProfileServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly ProfileService _service;
    private readonly string _dbPath;

    public ProfileServiceTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"langapp-test-{Guid.NewGuid():N}.db");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={_dbPath}")
            .Options;

        _db = new AppDbContext(options);
        _db.Database.Migrate();

        var mediator = new Mock<IMediator>();
        var profileContext = new CurrentProfileContext();
        var localization = new Mock<ILocalizationService>();

        _service = new ProfileService(_db, mediator.Object, profileContext, localization.Object);
    }

    [Fact]
    public async Task CreateProfile_AssignsEnglishAndDefaultExercises()
    {
        await DatabaseInitializer.InitializeAsync(_db);

        var profile = await _service.CreateAsync("Test User");

        var languages = await _db.ProfileLanguages
            .Include(pl => pl.Language)
            .Where(pl => pl.ProfileId == profile.Id)
            .ToListAsync();

        Assert.Single(languages);
        Assert.Equal("en", languages[0].Language.Code);

        var exerciseCount = await _db.ProfileExercises.CountAsync(pe => pe.ProfileId == profile.Id);
        var englishExerciseCount = await _db.ExerciseDefinitions.CountAsync(e => e.ModuleKey == "english" && e.IsEnabled);

        Assert.Equal(englishExerciseCount, exerciseCount);
        Assert.True(exerciseCount > 0);
    }

    public void Dispose()
    {
        _db.Dispose();
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
    }
}
