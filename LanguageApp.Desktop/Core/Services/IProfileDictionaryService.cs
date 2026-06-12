using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface IProfileDictionaryService
{
    Task<IReadOnlyList<ProfileDictionaryWord>> GetByProfileAndLanguageAsync(Guid profileId, Guid languageId, CancellationToken cancellationToken = default);
    Task<ProfileDictionaryWord> CreateAsync(ProfileDictionaryWord word, CancellationToken cancellationToken = default);
    Task UpdateAsync(ProfileDictionaryWord word, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
