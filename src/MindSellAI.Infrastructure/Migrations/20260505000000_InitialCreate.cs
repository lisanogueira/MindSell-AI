using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MindSellAI.Infrastructure.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "leads",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Email = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                Phone = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                Source = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                ConvertedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_leads", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "quizzes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                Slug = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_quizzes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Email = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                PasswordHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                LastLoginAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ai_analyses",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                LeadId = table.Column<Guid>(type: "uuid", nullable: false),
                QuizId = table.Column<Guid>(type: "uuid", nullable: true),
                InitialScore = table.Column<int>(type: "integer", nullable: false),
                LeadProfile = table.Column<string>(type: "character varying(800)", maxLength: 800, nullable: false),
                MainPain = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                AwarenessLevel = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                ProbableObjections = table.Column<string>(type: "jsonb", nullable: false),
                PersonalizedRecommendation = table.Column<string>(type: "character varying(1800)", maxLength: 1800, nullable: false),
                ShortSalesCopy = table.Column<string>(type: "character varying(2500)", maxLength: 2500, nullable: false),
                PersuasiveHeadline = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                FinalCta = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                RecommendedProduct = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                RawJson = table.Column<string>(type: "jsonb", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ai_analyses", x => x.Id);
                table.ForeignKey(
                    name: "FK_ai_analyses_leads_LeadId",
                    column: x => x.LeadId,
                    principalTable: "leads",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "questions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                QuizId = table.Column<Guid>(type: "uuid", nullable: false),
                Text = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                Type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_questions", x => x.Id);
                table.ForeignKey(
                    name: "FK_questions_quizzes_QuizId",
                    column: x => x.QuizId,
                    principalTable: "quizzes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "answer_options",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                Text = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                Score = table.Column<int>(type: "integer", nullable: false),
                EmotionalTag = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_answer_options", x => x.Id);
                table.ForeignKey(
                    name: "FK_answer_options_questions_QuestionId",
                    column: x => x.QuestionId,
                    principalTable: "questions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "product_offers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                LeadId = table.Column<Guid>(type: "uuid", nullable: false),
                AiAnalysisId = table.Column<Guid>(type: "uuid", nullable: false),
                ProductName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                Description = table.Column<string>(type: "character varying(1200)", maxLength: 1200, nullable: false),
                Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                DiscountPercentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                Bonus = table.Column<string>(type: "character varying(800)", maxLength: 800, nullable: false),
                SalesCopy = table.Column<string>(type: "character varying(2500)", maxLength: 2500, nullable: false),
                FinalCta = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                ConversionStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                ConvertedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_product_offers", x => x.Id);
                table.ForeignKey(
                    name: "FK_product_offers_ai_analyses_AiAnalysisId",
                    column: x => x.AiAnalysisId,
                    principalTable: "ai_analyses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_product_offers_leads_LeadId",
                    column: x => x.LeadId,
                    principalTable: "leads",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "quiz_responses",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                LeadId = table.Column<Guid>(type: "uuid", nullable: false),
                QuizId = table.Column<Guid>(type: "uuid", nullable: false),
                QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                AnswerOptionId = table.Column<Guid>(type: "uuid", nullable: false),
                Score = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_quiz_responses", x => x.Id);
                table.ForeignKey(
                    name: "FK_quiz_responses_answer_options_AnswerOptionId",
                    column: x => x.AnswerOptionId,
                    principalTable: "answer_options",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_quiz_responses_leads_LeadId",
                    column: x => x.LeadId,
                    principalTable: "leads",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_quiz_responses_questions_QuestionId",
                    column: x => x.QuestionId,
                    principalTable: "questions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_quiz_responses_quizzes_QuizId",
                    column: x => x.QuizId,
                    principalTable: "quizzes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(name: "IX_ai_analyses_LeadId", table: "ai_analyses", column: "LeadId", unique: true);
        migrationBuilder.CreateIndex(name: "IX_answer_options_QuestionId_SortOrder", table: "answer_options", columns: new[] { "QuestionId", "SortOrder" });
        migrationBuilder.CreateIndex(name: "IX_leads_Email", table: "leads", column: "Email", unique: true);
        migrationBuilder.CreateIndex(name: "IX_product_offers_AiAnalysisId", table: "product_offers", column: "AiAnalysisId", unique: true);
        migrationBuilder.CreateIndex(name: "IX_product_offers_LeadId", table: "product_offers", column: "LeadId", unique: true);
        migrationBuilder.CreateIndex(name: "IX_questions_QuizId_SortOrder", table: "questions", columns: new[] { "QuizId", "SortOrder" });
        migrationBuilder.CreateIndex(name: "IX_quiz_responses_AnswerOptionId", table: "quiz_responses", column: "AnswerOptionId");
        migrationBuilder.CreateIndex(name: "IX_quiz_responses_LeadId_QuizId_QuestionId", table: "quiz_responses", columns: new[] { "LeadId", "QuizId", "QuestionId" }, unique: true);
        migrationBuilder.CreateIndex(name: "IX_quiz_responses_QuestionId", table: "quiz_responses", column: "QuestionId");
        migrationBuilder.CreateIndex(name: "IX_quiz_responses_QuizId", table: "quiz_responses", column: "QuizId");
        migrationBuilder.CreateIndex(name: "IX_quizzes_Slug", table: "quizzes", column: "Slug", unique: true);
        migrationBuilder.CreateIndex(name: "IX_users_Email", table: "users", column: "Email", unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "product_offers");
        migrationBuilder.DropTable(name: "quiz_responses");
        migrationBuilder.DropTable(name: "users");
        migrationBuilder.DropTable(name: "ai_analyses");
        migrationBuilder.DropTable(name: "answer_options");
        migrationBuilder.DropTable(name: "leads");
        migrationBuilder.DropTable(name: "questions");
        migrationBuilder.DropTable(name: "quizzes");
    }
}
