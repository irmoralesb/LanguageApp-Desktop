using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Llm;
using LanguageApp.Desktop.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace LanguageApp.Desktop.Tests;

public sealed class ChatClientFactoryTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly ChatClientFactory _factory;

    public ChatClientFactoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        _db = new AppDbContext(options);
        _db.Database.OpenConnection();
        _db.Database.Migrate();

        var protector = new Mock<IApiKeyProtector>();
        _factory = new ChatClientFactory(_db, protector.Object);
    }

    [Fact]
    public void CreateForProfile_ThrowsWhenSettingsMissing()
    {
        var ex = Assert.Throws<LlmConfigurationException>(() => _factory.CreateForProfile(Guid.NewGuid()));
        Assert.Contains("not configured", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        _db.Database.CloseConnection();
        _db.Dispose();
    }
}
