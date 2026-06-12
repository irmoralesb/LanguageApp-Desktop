using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Data;

public static class DatabaseInitializer
{
    private static readonly Guid EnglishLanguageId = Guid.Parse("11111111-1111-1111-1111-111111111101");
    private static readonly Guid GermanLanguageId = Guid.Parse("11111111-1111-1111-1111-111111111102");

    public static async Task InitializeAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        await db.Database.MigrateAsync(cancellationToken);
        await SeedAsync(db, cancellationToken);
    }

    private static async Task SeedAsync(AppDbContext db, CancellationToken cancellationToken)
    {
        if (!await db.Languages.AnyAsync(cancellationToken))
        {
            db.Languages.AddRange(
                new Language
                {
                    Id = EnglishLanguageId,
                    Code = "en",
                    Name = "English",
                    ModuleKey = "english",
                    IsEnabled = true
                },
                new Language
                {
                    Id = GermanLanguageId,
                    Code = "de",
                    Name = "German",
                    ModuleKey = "german",
                    IsEnabled = false
                });
        }

        if (!await db.ExerciseDefinitions.AnyAsync(cancellationToken))
        {
            var exercises = new[]
            {
                ("prepositions", "Exercise_Prepositions", "Exercise_Prepositions_Desc", 1),
                ("phrasal_verbs", "Exercise_PhrasalVerbs", "Exercise_PhrasalVerbs_Desc", 2),
                ("chat_practice", "Exercise_ChatPractice", "Exercise_ChatPractice_Desc", 3),
                ("expressions", "Exercise_Expressions", "Exercise_Expressions_Desc", 4),
                ("confusable_words", "Exercise_ConfusableWords", "Exercise_ConfusableWords_Desc", 5),
                ("natural_rewrite", "Exercise_NaturalRewrite", "Exercise_NaturalRewrite_Desc", 6),
                ("register_switch", "Exercise_RegisterSwitch", "Exercise_RegisterSwitch_Desc", 7)
            };

            var sort = 1;
            foreach (var (key, nameKey, descKey, _) in exercises)
            {
                db.ExerciseDefinitions.Add(new ExerciseDefinition
                {
                    Id = Guid.NewGuid(),
                    ModuleKey = "english",
                    Key = key,
                    NameResourceKey = nameKey,
                    DescriptionResourceKey = descKey,
                    IsEnabled = true,
                    SortOrder = sort++
                });
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        await CatalogSeedRunner.SeedAsync(db, cancellationToken);
    }

    public static Guid EnglishLanguageIdValue => EnglishLanguageId;
}
