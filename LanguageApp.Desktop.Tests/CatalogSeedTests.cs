using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using LanguageApp.Desktop.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Tests;

public sealed class CatalogSeedTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly string _dbPath;

    public CatalogSeedTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"langapp-test-{Guid.NewGuid():N}.db");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={_dbPath}")
            .Options;
        _db = new AppDbContext(options);
        _db.Database.Migrate();
    }

    [Fact]
    public async Task SeedAsync_AppliesScriptsOnceAndMeetsMinimumCounts()
    {
        await DatabaseInitializer.InitializeAsync(_db);

        var historyCount = await _db.CatalogSeedHistories.CountAsync();
        Assert.Equal(10, historyCount);

        await CatalogSeedRunner.SeedAsync(_db);
        Assert.Equal(10, await _db.CatalogSeedHistories.CountAsync());

        var englishId = DatabaseInitializer.EnglishLanguageIdValue;
        Assert.True(await _db.CatalogNouns.CountAsync(n => n.LanguageId == englishId) >= 100);
        Assert.True(await _db.CatalogVerbs.CountAsync(v => v.LanguageId == englishId) >= 100);
        Assert.True(await _db.CatalogPhrasalVerbs.CountAsync(p => p.LanguageId == englishId) >= 100);
        Assert.True(await _db.CatalogPrepositions.CountAsync(p => p.LanguageId == englishId) >= 60);
    }

    [Fact]
    public async Task SeedAsync_HasNoDuplicateNounsPerLanguage()
    {
        await DatabaseInitializer.InitializeAsync(_db);
        var englishId = DatabaseInitializer.EnglishLanguageIdValue;
        var total = await _db.CatalogNouns.CountAsync(n => n.LanguageId == englishId);
        var distinct = await _db.CatalogNouns.Where(n => n.LanguageId == englishId).Select(n => n.Word).Distinct().CountAsync();
        Assert.Equal(total, distinct);
    }

    public void Dispose()
    {
        _db.Dispose();
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
    }
}

public sealed class NounCatalogServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly NounCatalogService _service;
    private readonly Guid _languageId = DatabaseInitializer.EnglishLanguageIdValue;
    private readonly string _dbPath;

    public NounCatalogServiceTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"langapp-test-{Guid.NewGuid():N}.db");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={_dbPath}")
            .Options;
        _db = new AppDbContext(options);
        _db.Database.Migrate();
        _service = new NounCatalogService(_db);
    }

    [Fact]
    public async Task Crud_RoundTripsNoun()
    {
        await DatabaseInitializer.InitializeAsync(_db);

        var created = await _service.CreateAsync(new CatalogNoun
        {
            LanguageId = _languageId,
            Word = "testword",
            PluralForm = "testwords",
            Translation = "palabra de prueba"
        });

        var list = await _service.GetByLanguageAsync(_languageId);
        Assert.Contains(list, n => n.Id == created.Id);

        created.Translation = "updated";
        await _service.UpdateAsync(created);
        var updated = (await _service.GetByLanguageAsync(_languageId)).First(n => n.Id == created.Id);
        Assert.Equal("updated", updated.Translation);

        await _service.DeleteAsync(created.Id);
        Assert.DoesNotContain(await _service.GetByLanguageAsync(_languageId), n => n.Id == created.Id);
    }

    public void Dispose()
    {
        _db.Dispose();
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
    }
}

public sealed class ProfileDictionaryServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly ProfileDictionaryService _service;
    private readonly ProfileService _profileService;
    private readonly string _dbPath;

    public ProfileDictionaryServiceTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"langapp-test-{Guid.NewGuid():N}.db");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={_dbPath}")
            .Options;
        _db = new AppDbContext(options);
        _db.Database.Migrate();
        _service = new ProfileDictionaryService(_db);
        var mediator = new Moq.Mock<MediatR.IMediator>();
        var profileContext = new CurrentProfileContext();
        var localization = new Moq.Mock<LanguageApp.Desktop.Core.Localization.ILocalizationService>();
        _profileService = new ProfileService(_db, mediator.Object, profileContext, localization.Object);
    }

    [Fact]
    public async Task Create_RejectsDuplicateWordForSameProfileAndLanguage()
    {
        await DatabaseInitializer.InitializeAsync(_db);
        var profile = await _profileService.CreateAsync("Dict User");
        var languageId = DatabaseInitializer.EnglishLanguageIdValue;

        await _service.CreateAsync(new ProfileDictionaryWord
        {
            ProfileId = profile.Id,
            LanguageId = languageId,
            Word = "hello"
        });

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await _service.CreateAsync(new ProfileDictionaryWord
            {
                ProfileId = profile.Id,
                LanguageId = languageId,
                Word = "hello"
            }));
    }

    public void Dispose()
    {
        _db.Dispose();
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
    }
}
