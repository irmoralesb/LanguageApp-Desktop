using LanguageApp.Desktop.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Desktop.Infrastructure.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<ProfileLlmSettings> ProfileLlmSettings => Set<ProfileLlmSettings>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<ProfileLanguage> ProfileLanguages => Set<ProfileLanguage>();
    public DbSet<ExerciseDefinition> ExerciseDefinitions => Set<ExerciseDefinition>();
    public DbSet<ProfileExercise> ProfileExercises => Set<ProfileExercise>();
    public DbSet<CatalogVerb> CatalogVerbs => Set<CatalogVerb>();
    public DbSet<CatalogVerbConjugation> CatalogVerbConjugations => Set<CatalogVerbConjugation>();
    public DbSet<CatalogNoun> CatalogNouns => Set<CatalogNoun>();
    public DbSet<CatalogPreposition> CatalogPrepositions => Set<CatalogPreposition>();
    public DbSet<CatalogPhrasalVerb> CatalogPhrasalVerbs => Set<CatalogPhrasalVerb>();
    public DbSet<CatalogSaying> CatalogSayings => Set<CatalogSaying>();
    public DbSet<CatalogIdiom> CatalogIdioms => Set<CatalogIdiom>();
    public DbSet<CatalogAdjective> CatalogAdjectives => Set<CatalogAdjective>();
    public DbSet<CatalogAdverb> CatalogAdverbs => Set<CatalogAdverb>();
    public DbSet<CatalogCollocation> CatalogCollocations => Set<CatalogCollocation>();
    public DbSet<CatalogContraction> CatalogContractions => Set<CatalogContraction>();
    public DbSet<ProfileDictionaryWord> ProfileDictionaryWords => Set<ProfileDictionaryWord>();
    public DbSet<CatalogSeedHistory> CatalogSeedHistories => Set<CatalogSeedHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Profile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DisplayName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.UiCulture).HasMaxLength(10).IsRequired();
        });

        modelBuilder.Entity<ProfileLlmSettings>(entity =>
        {
            entity.HasKey(e => e.ProfileId);
            entity.Property(e => e.Provider).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ApiBaseUrl).HasMaxLength(500);
            entity.Property(e => e.Model).HasMaxLength(100).IsRequired();
            entity.HasOne(e => e.Profile)
                .WithOne(p => p.LlmSettings)
                .HasForeignKey<ProfileLlmSettings>(e => e.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.Code).HasMaxLength(10).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ModuleKey).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<ProfileLanguage>(entity =>
        {
            entity.HasKey(e => new { e.ProfileId, e.LanguageId });
            entity.HasOne(e => e.Profile).WithMany(p => p.ProfileLanguages).HasForeignKey(e => e.ProfileId);
            entity.HasOne(e => e.Language).WithMany(l => l.ProfileLanguages).HasForeignKey(e => e.LanguageId);
        });

        modelBuilder.Entity<ExerciseDefinition>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.ModuleKey, e.Key }).IsUnique();
            entity.Property(e => e.ModuleKey).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Key).HasMaxLength(100).IsRequired();
            entity.Property(e => e.NameResourceKey).HasMaxLength(100).IsRequired();
            entity.Property(e => e.DescriptionResourceKey).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<ProfileExercise>(entity =>
        {
            entity.HasKey(e => new { e.ProfileId, e.ExerciseDefinitionId });
            entity.HasOne(e => e.Profile).WithMany(p => p.ProfileExercises).HasForeignKey(e => e.ProfileId);
            entity.HasOne(e => e.ExerciseDefinition).WithMany(d => d.ProfileExercises).HasForeignKey(e => e.ExerciseDefinitionId);
        });

        modelBuilder.Entity<CatalogVerb>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.LanguageId, e.Infinitive }).IsUnique();
            entity.Property(e => e.Infinitive).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Translation).HasMaxLength(200);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.HasOne(e => e.Language).WithMany().HasForeignKey(e => e.LanguageId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogVerbConjugation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.VerbId, e.Tense, e.Pronoun }).IsUnique();
            entity.Property(e => e.Tense).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Pronoun).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Form).HasMaxLength(100).IsRequired();
            entity.HasOne(e => e.Verb).WithMany(v => v.Conjugations).HasForeignKey(e => e.VerbId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogNoun>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.LanguageId, e.Word }).IsUnique();
            entity.Property(e => e.Word).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PluralForm).HasMaxLength(100);
            entity.Property(e => e.Translation).HasMaxLength(200);
            entity.HasOne(e => e.Language).WithMany().HasForeignKey(e => e.LanguageId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogPreposition>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.LanguageId, e.Word }).IsUnique();
            entity.Property(e => e.Word).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Meaning).HasMaxLength(300);
            entity.Property(e => e.Example).HasMaxLength(500);
            entity.HasOne(e => e.Language).WithMany().HasForeignKey(e => e.LanguageId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogPhrasalVerb>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.LanguageId, e.Verb, e.Particle }).IsUnique();
            entity.Property(e => e.Verb).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Particle).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Meaning).HasMaxLength(300).IsRequired();
            entity.Property(e => e.Example).HasMaxLength(500);
            entity.HasOne(e => e.Language).WithMany().HasForeignKey(e => e.LanguageId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogSaying>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.LanguageId, e.Text }).IsUnique();
            entity.Property(e => e.Text).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Meaning).HasMaxLength(500);
            entity.HasOne(e => e.Language).WithMany().HasForeignKey(e => e.LanguageId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogIdiom>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.LanguageId, e.Text }).IsUnique();
            entity.Property(e => e.Text).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Meaning).HasMaxLength(500);
            entity.Property(e => e.Example).HasMaxLength(500);
            entity.HasOne(e => e.Language).WithMany().HasForeignKey(e => e.LanguageId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogAdjective>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.LanguageId, e.Word }).IsUnique();
            entity.Property(e => e.Word).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ComparativeForm).HasMaxLength(100);
            entity.Property(e => e.SuperlativeForm).HasMaxLength(100);
            entity.Property(e => e.Translation).HasMaxLength(200);
            entity.HasOne(e => e.Language).WithMany().HasForeignKey(e => e.LanguageId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogAdverb>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.LanguageId, e.Word }).IsUnique();
            entity.Property(e => e.Word).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Translation).HasMaxLength(200);
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.HasOne(e => e.Language).WithMany().HasForeignKey(e => e.LanguageId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogCollocation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.LanguageId, e.Phrase }).IsUnique();
            entity.Property(e => e.Phrase).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Meaning).HasMaxLength(300);
            entity.Property(e => e.Example).HasMaxLength(500);
            entity.HasOne(e => e.Language).WithMany().HasForeignKey(e => e.LanguageId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogContraction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.LanguageId, e.Contraction }).IsUnique();
            entity.Property(e => e.Contraction).HasMaxLength(50).IsRequired();
            entity.Property(e => e.FullForm).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Example).HasMaxLength(500);
            entity.HasOne(e => e.Language).WithMany().HasForeignKey(e => e.LanguageId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProfileDictionaryWord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.ProfileId, e.LanguageId, e.Word }).IsUnique();
            entity.Property(e => e.Word).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.HasOne(e => e.Profile).WithMany().HasForeignKey(e => e.ProfileId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Language).WithMany().HasForeignKey(e => e.LanguageId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogSeedHistory>(entity =>
        {
            entity.HasKey(e => e.ScriptName);
            entity.Property(e => e.ScriptName).HasMaxLength(200).IsRequired();
        });
    }
}
