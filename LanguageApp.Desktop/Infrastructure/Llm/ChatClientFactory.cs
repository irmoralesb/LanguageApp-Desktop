using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Infrastructure.Data;
using LanguageApp.Desktop.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OpenAI;

namespace LanguageApp.Desktop.Infrastructure.Llm;

public sealed class ChatClientFactory : IChatClientFactory
{
    private readonly AppDbContext _db;
    private readonly IApiKeyProtector _apiKeyProtector;

    public ChatClientFactory(AppDbContext db, IApiKeyProtector apiKeyProtector)
    {
        _db = db;
        _apiKeyProtector = apiKeyProtector;
    }

    public IChatClient CreateForProfile(Guid profileId)
    {
        var settings = _db.ProfileLlmSettings.AsNoTracking()
            .FirstOrDefault(s => s.ProfileId == profileId);

        if (settings is null || string.IsNullOrWhiteSpace(settings.ApiBaseUrl))
            throw new LlmConfigurationException("LLM settings are not configured. Open Management and add your API URL and key.");

        if (settings.EncryptedApiKey is null || settings.EncryptedApiKey.Length == 0)
            throw new LlmConfigurationException("LLM API key is missing. Open Management and add your API key.");

        var apiKey = _apiKeyProtector.Unprotect(settings.EncryptedApiKey);
        var endpoint = new Uri(settings.ApiBaseUrl.TrimEnd('/') + "/");

        var client = new OpenAIClient(new System.ClientModel.ApiKeyCredential(apiKey), new OpenAIClientOptions
        {
            Endpoint = endpoint
        });

        return client.GetChatClient(settings.Model).AsIChatClient();
    }

    public async Task<bool> TestConnectionAsync(Guid profileId, CancellationToken cancellationToken = default)
    {
        var client = CreateForProfile(profileId);
        var response = await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "Reply with the single word: ok")],
            cancellationToken: cancellationToken);
        return !string.IsNullOrWhiteSpace(response.Text);
    }
}
