using LanguageApp.Desktop.Infrastructure.Data.Entities;

namespace LanguageApp.Desktop.Core.Services;

public interface IProfileService
{
    Task<IReadOnlyList<Profile>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Profile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Profile> CreateAsync(string displayName, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, string displayName, string uiCulture, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task SelectProfileAsync(Guid id, CancellationToken cancellationToken = default);
}
