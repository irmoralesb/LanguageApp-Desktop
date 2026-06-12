using LanguageApp.Desktop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Services;

internal static class CatalogServiceHelper
{
    public static async Task EnsureLanguageExistsAsync(AppDbContext db, Guid languageId, CancellationToken cancellationToken)
    {
        if (!await db.Languages.AnyAsync(l => l.Id == languageId, cancellationToken))
            throw new InvalidOperationException("Language not found.");
    }
}
