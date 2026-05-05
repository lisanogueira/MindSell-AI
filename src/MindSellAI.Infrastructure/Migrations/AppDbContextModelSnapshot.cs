using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using MindSellAI.Infrastructure.Persistence;

#nullable disable

namespace MindSellAI.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "8.0.0");

        var objectionsConverter = new ValueConverter<List<string>, string>(
            value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
            value => JsonSerializer.Deserialize<List<string>>(value, (JsonSerializerOptions?)null) ?? new List<string>());

        modelBuilder.Entity("MindSellAI.Domain.Entities.AiAnalysis", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<string>("AwarenessLevel").IsRequired().HasMaxLength(120).HasColumnType("character varying(120)");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("FinalCta").IsRequired().HasMaxLength(300).HasColumnType("character varying(300)");
            b.Property<int>("InitialScore").HasColumnType("integer");
            b.Property<Guid>("LeadId").HasColumnType("uuid");
            b.Property<string>("LeadProfile").IsRequired().HasMaxLength(800).HasColumnType("character varying(800)");
            b.Property<string>("MainPain").IsRequired().HasMaxLength(250).HasColumnType("character varying(250)");
            b.Property<string>("PersonalizedRecommendation").IsRequired().HasMaxLength(1800).HasColumnType("character varying(1800)");
            b.Property<List<string>>("ProbableObjections").IsRequired().HasColumnType("jsonb").HasConversion(objectionsConverter);
            b.Property<Guid?>("QuizId").HasColumnType("uuid");
            b.Property<string>("RawJson").IsRequired().HasColumnType("jsonb");
            b.Property<string>("RecommendedProduct").IsRequired().HasMaxLength(180).HasColumnType("character varying(180)");
            b.Property<string>("ShortSalesCopy").IsRequired().HasMaxLength(2500).HasColumnType("character varying(2500)");
            b.Property<string>("PersuasiveHeadline").IsRequired().HasMaxLength(250).HasColumnType("character varying(250)");
            b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("LeadId").IsUnique();
            b.ToTable("ai_analyses");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.AnswerOption", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("EmotionalTag").IsRequired().HasMaxLength(80).HasColumnType("character varying(80)");
            b.Property<Guid>("QuestionId").HasColumnType("uuid");
            b.Property<int>("Score").HasColumnType("integer");
            b.Property<int>("SortOrder").HasColumnType("integer");
            b.Property<string>("Text").IsRequired().HasMaxLength(300).HasColumnType("character varying(300)");
            b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("QuestionId", "SortOrder");
            b.ToTable("answer_options");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.Lead", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTimeOffset?>("ConvertedAt").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("Email").IsRequired().HasMaxLength(180).HasColumnType("character varying(180)");
            b.Property<string>("Name").IsRequired().HasMaxLength(120).HasColumnType("character varying(120)");
            b.Property<string>("Phone").HasMaxLength(40).HasColumnType("character varying(40)");
            b.Property<string>("Source").HasMaxLength(120).HasColumnType("character varying(120)");
            b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("Email").IsUnique();
            b.ToTable("leads");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.ProductOffer", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<Guid>("AiAnalysisId").HasColumnType("uuid");
            b.Property<string>("Bonus").IsRequired().HasMaxLength(800).HasColumnType("character varying(800)");
            b.Property<string>("ConversionStatus").IsRequired().HasMaxLength(32).HasColumnType("character varying(32)");
            b.Property<DateTimeOffset?>("ConvertedAt").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("Description").IsRequired().HasMaxLength(1200).HasColumnType("character varying(1200)");
            b.Property<decimal>("DiscountPercentage").HasPrecision(5, 2).HasColumnType("numeric(5,2)");
            b.Property<string>("FinalCta").IsRequired().HasMaxLength(300).HasColumnType("character varying(300)");
            b.Property<Guid>("LeadId").HasColumnType("uuid");
            b.Property<decimal>("Price").HasPrecision(10, 2).HasColumnType("numeric(10,2)");
            b.Property<string>("ProductName").IsRequired().HasMaxLength(180).HasColumnType("character varying(180)");
            b.Property<string>("SalesCopy").IsRequired().HasMaxLength(2500).HasColumnType("character varying(2500)");
            b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("AiAnalysisId").IsUnique();
            b.HasIndex("LeadId").IsUnique();
            b.ToTable("product_offers");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.Question", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<Guid>("QuizId").HasColumnType("uuid");
            b.Property<int>("SortOrder").HasColumnType("integer");
            b.Property<string>("Text").IsRequired().HasMaxLength(500).HasColumnType("character varying(500)");
            b.Property<string>("Type").IsRequired().HasMaxLength(40).HasColumnType("character varying(40)");
            b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("QuizId", "SortOrder");
            b.ToTable("questions");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.Quiz", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("Description").IsRequired().HasMaxLength(1000).HasColumnType("character varying(1000)");
            b.Property<bool>("IsActive").HasColumnType("boolean");
            b.Property<string>("Slug").IsRequired().HasMaxLength(180).HasColumnType("character varying(180)");
            b.Property<string>("Title").IsRequired().HasMaxLength(160).HasColumnType("character varying(160)");
            b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("Slug").IsUnique();
            b.ToTable("quizzes");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.QuizResponse", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<Guid>("AnswerOptionId").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<Guid>("LeadId").HasColumnType("uuid");
            b.Property<Guid>("QuestionId").HasColumnType("uuid");
            b.Property<Guid>("QuizId").HasColumnType("uuid");
            b.Property<int>("Score").HasColumnType("integer");
            b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("AnswerOptionId");
            b.HasIndex("LeadId", "QuizId", "QuestionId").IsUnique();
            b.HasIndex("QuestionId");
            b.HasIndex("QuizId");
            b.ToTable("quiz_responses");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.User", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("Email").IsRequired().HasMaxLength(180).HasColumnType("character varying(180)");
            b.Property<DateTimeOffset?>("LastLoginAt").HasColumnType("timestamp with time zone");
            b.Property<string>("Name").IsRequired().HasMaxLength(120).HasColumnType("character varying(120)");
            b.Property<string>("PasswordHash").IsRequired().HasMaxLength(500).HasColumnType("character varying(500)");
            b.Property<string>("Role").IsRequired().HasMaxLength(32).HasColumnType("character varying(32)");
            b.Property<DateTimeOffset?>("UpdatedAt").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("Email").IsUnique();
            b.ToTable("users");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.AiAnalysis", b =>
        {
            b.HasOne("MindSellAI.Domain.Entities.Lead", "Lead")
                .WithOne("AiAnalysis")
                .HasForeignKey("MindSellAI.Domain.Entities.AiAnalysis", "LeadId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.Navigation("Lead");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.AnswerOption", b =>
        {
            b.HasOne("MindSellAI.Domain.Entities.Question", "Question")
                .WithMany("AnswerOptions")
                .HasForeignKey("QuestionId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.Navigation("Question");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.ProductOffer", b =>
        {
            b.HasOne("MindSellAI.Domain.Entities.AiAnalysis", "AiAnalysis")
                .WithOne("ProductOffer")
                .HasForeignKey("MindSellAI.Domain.Entities.ProductOffer", "AiAnalysisId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.HasOne("MindSellAI.Domain.Entities.Lead", "Lead")
                .WithMany()
                .HasForeignKey("LeadId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.Navigation("AiAnalysis");
            b.Navigation("Lead");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.Question", b =>
        {
            b.HasOne("MindSellAI.Domain.Entities.Quiz", "Quiz")
                .WithMany("Questions")
                .HasForeignKey("QuizId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.Navigation("Quiz");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.QuizResponse", b =>
        {
            b.HasOne("MindSellAI.Domain.Entities.AnswerOption", "AnswerOption")
                .WithMany()
                .HasForeignKey("AnswerOptionId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne("MindSellAI.Domain.Entities.Lead", "Lead")
                .WithMany("QuizResponses")
                .HasForeignKey("LeadId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.HasOne("MindSellAI.Domain.Entities.Question", "Question")
                .WithMany()
                .HasForeignKey("QuestionId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne("MindSellAI.Domain.Entities.Quiz", "Quiz")
                .WithMany()
                .HasForeignKey("QuizId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.Navigation("AnswerOption");
            b.Navigation("Lead");
            b.Navigation("Question");
            b.Navigation("Quiz");
        });

        modelBuilder.Entity("MindSellAI.Domain.Entities.AiAnalysis", b => b.Navigation("ProductOffer"));
        modelBuilder.Entity("MindSellAI.Domain.Entities.Lead", b =>
        {
            b.Navigation("AiAnalysis");
            b.Navigation("QuizResponses");
        });
        modelBuilder.Entity("MindSellAI.Domain.Entities.Question", b => b.Navigation("AnswerOptions"));
        modelBuilder.Entity("MindSellAI.Domain.Entities.Quiz", b => b.Navigation("Questions"));
#pragma warning restore 612, 618
    }
}
