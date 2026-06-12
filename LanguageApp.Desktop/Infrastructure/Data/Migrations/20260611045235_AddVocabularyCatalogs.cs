using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageApp.Desktop.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddVocabularyCatalogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CatalogAdjectives",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Word = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ComparativeForm = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    SuperlativeForm = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Translation = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogAdjectives", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogAdjectives_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CatalogAdverbs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Word = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Translation = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogAdverbs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogAdverbs_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CatalogCollocations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Phrase = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Meaning = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    Example = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogCollocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogCollocations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CatalogContractions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Contraction = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    FullForm = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Example = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogContractions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogContractions_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CatalogIdioms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Text = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Meaning = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Example = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogIdioms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogIdioms_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CatalogNouns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Word = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PluralForm = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Translation = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    FrequencyRank = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogNouns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogNouns_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CatalogPhrasalVerbs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Verb = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Particle = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Meaning = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Example = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogPhrasalVerbs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogPhrasalVerbs_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CatalogPrepositions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Word = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Meaning = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    Example = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogPrepositions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogPrepositions_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CatalogSayings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Text = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Meaning = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogSayings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogSayings_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CatalogSeedHistories",
                columns: table => new
                {
                    ScriptName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    AppliedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogSeedHistories", x => x.ScriptName);
                });

            migrationBuilder.CreateTable(
                name: "CatalogVerbs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Infinitive = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Translation = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogVerbs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogVerbs_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProfileDictionaryWords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ProfileId = table.Column<Guid>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Word = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileDictionaryWords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileDictionaryWords_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProfileDictionaryWords_Profiles_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "Profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CatalogVerbConjugations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    VerbId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Tense = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Pronoun = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Form = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogVerbConjugations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogVerbConjugations_CatalogVerbs_VerbId",
                        column: x => x.VerbId,
                        principalTable: "CatalogVerbs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CatalogAdjectives_LanguageId_Word",
                table: "CatalogAdjectives",
                columns: new[] { "LanguageId", "Word" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogAdverbs_LanguageId_Word",
                table: "CatalogAdverbs",
                columns: new[] { "LanguageId", "Word" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogCollocations_LanguageId_Phrase",
                table: "CatalogCollocations",
                columns: new[] { "LanguageId", "Phrase" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogContractions_LanguageId_Contraction",
                table: "CatalogContractions",
                columns: new[] { "LanguageId", "Contraction" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogIdioms_LanguageId_Text",
                table: "CatalogIdioms",
                columns: new[] { "LanguageId", "Text" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogNouns_LanguageId_Word",
                table: "CatalogNouns",
                columns: new[] { "LanguageId", "Word" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogPhrasalVerbs_LanguageId_Verb_Particle",
                table: "CatalogPhrasalVerbs",
                columns: new[] { "LanguageId", "Verb", "Particle" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogPrepositions_LanguageId_Word",
                table: "CatalogPrepositions",
                columns: new[] { "LanguageId", "Word" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogSayings_LanguageId_Text",
                table: "CatalogSayings",
                columns: new[] { "LanguageId", "Text" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogVerbConjugations_VerbId_Tense_Pronoun",
                table: "CatalogVerbConjugations",
                columns: new[] { "VerbId", "Tense", "Pronoun" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogVerbs_LanguageId_Infinitive",
                table: "CatalogVerbs",
                columns: new[] { "LanguageId", "Infinitive" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDictionaryWords_LanguageId",
                table: "ProfileDictionaryWords",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDictionaryWords_ProfileId_LanguageId_Word",
                table: "ProfileDictionaryWords",
                columns: new[] { "ProfileId", "LanguageId", "Word" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CatalogAdjectives");

            migrationBuilder.DropTable(
                name: "CatalogAdverbs");

            migrationBuilder.DropTable(
                name: "CatalogCollocations");

            migrationBuilder.DropTable(
                name: "CatalogContractions");

            migrationBuilder.DropTable(
                name: "CatalogIdioms");

            migrationBuilder.DropTable(
                name: "CatalogNouns");

            migrationBuilder.DropTable(
                name: "CatalogPhrasalVerbs");

            migrationBuilder.DropTable(
                name: "CatalogPrepositions");

            migrationBuilder.DropTable(
                name: "CatalogSayings");

            migrationBuilder.DropTable(
                name: "CatalogSeedHistories");

            migrationBuilder.DropTable(
                name: "CatalogVerbConjugations");

            migrationBuilder.DropTable(
                name: "ProfileDictionaryWords");

            migrationBuilder.DropTable(
                name: "CatalogVerbs");
        }
    }
}
