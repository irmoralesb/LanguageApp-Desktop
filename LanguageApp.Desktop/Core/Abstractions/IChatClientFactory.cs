using Microsoft.Extensions.AI;

namespace LanguageApp.Desktop.Core.Abstractions;

public interface IChatClientFactory
{
    IChatClient CreateForProfile(Guid profileId);
    Task<bool> TestConnectionAsync(Guid profileId, CancellationToken cancellationToken = default);
}
