using System.Data;
using System.Data.Common;
using System.IO;
using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Data;

public static class CatalogSeedRunner
{
    private static readonly string[] ScriptOrder =
    [
        "verbs_en.sql",
        "nouns_en.sql",
        "prepositions_en.sql",
        "phrasal_verbs_en.sql",
        "sayings_en.sql",
        "idioms_en.sql",
        "adjectives_en.sql",
        "adverbs_en.sql",
        "collocations_en.sql",
        "contractions_en.sql"
    ];

    private static readonly Dictionary<string, int> MinimumCounts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["verbs_en.sql"] = 100,
        ["nouns_en.sql"] = 100,
        ["prepositions_en.sql"] = 60,
        ["phrasal_verbs_en.sql"] = 100,
        ["sayings_en.sql"] = 50,
        ["idioms_en.sql"] = 100,
        ["adjectives_en.sql"] = 100,
        ["adverbs_en.sql"] = 100,
        ["collocations_en.sql"] = 100,
        ["contractions_en.sql"] = 40
    };

    public static async Task SeedAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        if (!await db.Languages.AnyAsync(l => l.Id == DatabaseInitializer.EnglishLanguageIdValue, cancellationToken))
            throw new InvalidOperationException("English language must exist before catalog seeding.");

        var assembly = typeof(CatalogSeedRunner).Assembly;
        var applied = await db.CatalogSeedHistories
            .Select(h => h.ScriptName)
            .ToListAsync(cancellationToken);

        var connection = db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        await using (var pragma = connection.CreateCommand())
        {
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            await pragma.ExecuteNonQueryAsync(cancellationToken);
        }

        foreach (var scriptName in ScriptOrder)
        {
            if (applied.Contains(scriptName))
                continue;

            var resourceName = assembly.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith($".{scriptName}", StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException($"Embedded seed script not found: {scriptName}");

            await using var stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Could not open seed script stream: {scriptName}");

            using var reader = new StreamReader(stream);
            var sql = await reader.ReadToEndAsync(cancellationToken);

            await ExecuteScriptAsync(connection, sql, scriptName, cancellationToken);

            db.CatalogSeedHistories.Add(new CatalogSeedHistory
            {
                ScriptName = scriptName,
                AppliedAt = DateTime.UtcNow
            });

            await db.SaveChangesAsync(cancellationToken);
        }

        db.ChangeTracker.Clear();
        await ValidateCountsAsync(db, cancellationToken);
    }

    private static async Task ExecuteScriptAsync(
        DbConnection connection,
        string sql,
        string scriptName,
        CancellationToken cancellationToken)
    {
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        foreach (var statement in SplitStatements(sql))
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = statement;

            try
            {
                await command.ExecuteNonQueryAsync(cancellationToken);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19 &&
                                             ex.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
            {
                // Idempotent when natural keys already exist.
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed executing seed statement in {scriptName}: {statement}", ex);
            }
        }

        await transaction.CommitAsync(cancellationToken);
    }

    internal static IEnumerable<string> SplitStatements(string sql)
    {
        foreach (var rawLine in sql.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var line = rawLine.TrimEnd('\r').Trim();
            if (line.Length > 0 && !line.StartsWith("--", StringComparison.Ordinal))
                yield return line;
        }
    }

    internal static async Task ValidateCountsAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        var englishId = DatabaseInitializer.EnglishLanguageIdValue;

        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["verbs_en.sql"] = await db.CatalogVerbs.CountAsync(v => v.LanguageId == englishId, cancellationToken),
            ["nouns_en.sql"] = await db.CatalogNouns.CountAsync(n => n.LanguageId == englishId, cancellationToken),
            ["prepositions_en.sql"] = await db.CatalogPrepositions.CountAsync(p => p.LanguageId == englishId, cancellationToken),
            ["phrasal_verbs_en.sql"] = await db.CatalogPhrasalVerbs.CountAsync(p => p.LanguageId == englishId, cancellationToken),
            ["sayings_en.sql"] = await db.CatalogSayings.CountAsync(s => s.LanguageId == englishId, cancellationToken),
            ["idioms_en.sql"] = await db.CatalogIdioms.CountAsync(i => i.LanguageId == englishId, cancellationToken),
            ["adjectives_en.sql"] = await db.CatalogAdjectives.CountAsync(a => a.LanguageId == englishId, cancellationToken),
            ["adverbs_en.sql"] = await db.CatalogAdverbs.CountAsync(a => a.LanguageId == englishId, cancellationToken),
            ["collocations_en.sql"] = await db.CatalogCollocations.CountAsync(c => c.LanguageId == englishId, cancellationToken),
            ["contractions_en.sql"] = await db.CatalogContractions.CountAsync(c => c.LanguageId == englishId, cancellationToken)
        };

        foreach (var (script, minimum) in MinimumCounts)
        {
            if (!counts.TryGetValue(script, out var count) || count < minimum)
                throw new InvalidOperationException($"Seed validation failed for {script}: expected at least {minimum}, found {count}.");
        }
    }
}
