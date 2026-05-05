using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MindSellAI.Application.Common.Exceptions;
using MindSellAI.Application.DTOs.Ai;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Application.Options;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Infrastructure.AI;

public sealed class OpenAiAnalysisService : IAiAnalysisService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    private const string SystemPrompt = """
        Voce e uma IA especialista em psicologia de compra, copywriting etico e vendas de produtos digitais.
        Analise as respostas do quiz e gere uma recomendacao personalizada para ajudar o lead a tomar uma decisao informada.
        Use linguagem clara, persuasiva e responsavel. Nao prometa resultados garantidos.
        Responda somente com JSON valido seguindo exatamente o schema solicitado.
        """;

    private readonly HttpClient _httpClient;
    private readonly OpenAiOptions _options;
    private readonly ILeadRepository _leads;
    private readonly IQuizResponseRepository _quizResponses;
    private readonly IAiAnalysisRepository _analyses;
    private readonly IProductOfferRepository _offers;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<OpenAiAnalysisService> _logger;

    public OpenAiAnalysisService(
        HttpClient httpClient,
        IOptions<OpenAiOptions> options,
        ILeadRepository leads,
        IQuizResponseRepository quizResponses,
        IAiAnalysisRepository analyses,
        IProductOfferRepository offers,
        IUnitOfWork unitOfWork,
        ILogger<OpenAiAnalysisService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _leads = leads;
        _quizResponses = quizResponses;
        _analyses = analyses;
        _offers = offers;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<AiAnalysisDto> AnalyzeLeadAsync(Guid leadId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new ExternalServiceException("OPENAI_API_KEY is not configured.");
        }

        var lead = await _leads.GetByIdAsync(leadId, cancellationToken)
            ?? throw new NotFoundException("Lead", leadId);

        var allResponses = await _quizResponses.GetByLeadIdAsync(leadId, cancellationToken);
        if (allResponses.Count == 0)
        {
            throw new ValidationException("Lead must answer a quiz before AI analysis.");
        }

        var latestQuizId = allResponses.OrderByDescending(x => x.CreatedAt).First().QuizId;
        var responses = allResponses.Where(x => x.QuizId == latestQuizId).ToList();
        var initialScore = responses.Sum(x => x.Score);
        var context = BuildPromptContext(lead, latestQuizId, initialScore, responses);

        var requestBody = new
        {
            model = _options.Model,
            input = new object[]
            {
                new { role = "system", content = SystemPrompt },
                new
                {
                    role = "user",
                    content = "Analise este contexto de quiz e retorne o JSON estruturado:\n" +
                              JsonSerializer.Serialize(context, JsonOptions)
                }
            },
            text = new
            {
                format = BuildResponseFormat()
            },
            max_output_tokens = _options.MaxOutputTokens
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "responses");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        request.Content = new StringContent(JsonSerializer.Serialize(requestBody, JsonOptions), Encoding.UTF8, "application/json");

        _logger.LogInformation("Sending lead {LeadId} quiz responses to OpenAI model {Model}", leadId, _options.Model);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new ExternalServiceException($"OpenAI API returned {(int)response.StatusCode}: {Truncate(responseJson, 500)}");
        }

        var outputText = ExtractOutputText(responseJson);
        var aiResult = JsonSerializer.Deserialize<OpenAiAnalysisResponse>(outputText, JsonOptions)
            ?? throw new ExternalServiceException("OpenAI returned an empty analysis payload.");

        var analysis = await UpsertAnalysisAsync(lead, latestQuizId, initialScore, aiResult, outputText, cancellationToken);
        await UpsertOfferAsync(lead, analysis, aiResult, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(analysis);
    }

    public async Task<AiAnalysisDto> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken)
    {
        var analysis = await _analyses.GetByLeadIdAsync(leadId, cancellationToken)
            ?? throw new NotFoundException("AI analysis for lead", leadId);

        return ToDto(analysis);
    }

    private async Task<AiAnalysis> UpsertAnalysisAsync(
        Lead lead,
        Guid quizId,
        int initialScore,
        OpenAiAnalysisResponse aiResult,
        string rawJson,
        CancellationToken cancellationToken)
    {
        var analysis = await _analyses.GetByLeadIdAsync(lead.Id, cancellationToken);
        if (analysis is null)
        {
            analysis = new AiAnalysis { LeadId = lead.Id };
            await _analyses.AddAsync(analysis, cancellationToken);
        }

        analysis.QuizId = quizId;
        analysis.InitialScore = initialScore;
        analysis.LeadProfile = aiResult.LeadProfile.Trim();
        analysis.MainPain = aiResult.MainPain.Trim();
        analysis.AwarenessLevel = aiResult.AwarenessLevel.Trim();
        analysis.ProbableObjections = aiResult.ProbableObjections.Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
        analysis.PersonalizedRecommendation = aiResult.PersonalizedRecommendation.Trim();
        analysis.ShortSalesCopy = aiResult.ShortSalesCopy.Trim();
        analysis.PersuasiveHeadline = aiResult.PersuasiveHeadline.Trim();
        analysis.FinalCta = aiResult.FinalCta.Trim();
        analysis.RecommendedProduct = aiResult.RecommendedProduct.Trim();
        analysis.RawJson = rawJson;

        return analysis;
    }

    private async Task UpsertOfferAsync(
        Lead lead,
        AiAnalysis analysis,
        OpenAiAnalysisResponse aiResult,
        CancellationToken cancellationToken)
    {
        var offer = await _offers.GetByLeadIdAsync(lead.Id, cancellationToken);
        if (offer is null)
        {
            offer = new ProductOffer
            {
                LeadId = lead.Id,
                AiAnalysisId = analysis.Id
            };
            await _offers.AddAsync(offer, cancellationToken);
        }

        offer.AiAnalysisId = analysis.Id;
        offer.ProductName = aiResult.RecommendedProduct.Trim();
        offer.Description = aiResult.PersonalizedRecommendation.Trim();
        offer.Price = 497m;
        offer.DiscountPercentage = 20m;
        offer.Bonus = $"Plano de acao personalizado para {lead.Name}";
        offer.SalesCopy = aiResult.ShortSalesCopy.Trim();
        offer.FinalCta = aiResult.FinalCta.Trim();
    }

    private static object BuildPromptContext(Lead lead, Guid quizId, int initialScore, IReadOnlyList<QuizResponse> responses)
    {
        return new
        {
            lead = new
            {
                lead.Id,
                lead.Name,
                lead.Email,
                lead.Source
            },
            quiz = new
            {
                quizId,
                title = responses.First().Quiz.Title,
                initialScore,
                initialSegment = GetInitialSegment(initialScore)
            },
            answers = responses.Select(response => new
            {
                question = response.Question.Text,
                selectedAnswer = response.AnswerOption.Text,
                response.Score,
                emotionalTag = response.AnswerOption.EmotionalTag
            })
        };
    }

    private static object BuildResponseFormat()
    {
        var properties = new Dictionary<string, object>
        {
            ["lead_profile"] = new { type = "string" },
            ["main_pain"] = new { type = "string" },
            ["awareness_level"] = new { type = "string" },
            ["probable_objections"] = new { type = "array", items = new { type = "string" } },
            ["personalized_recommendation"] = new { type = "string" },
            ["short_sales_copy"] = new { type = "string" },
            ["persuasive_headline"] = new { type = "string" },
            ["final_cta"] = new { type = "string" },
            ["recommended_product"] = new { type = "string" }
        };

        return new
        {
            type = "json_schema",
            name = "mind_sell_ai_analysis",
            strict = true,
            schema = new
            {
                type = "object",
                additionalProperties = false,
                properties,
                required = properties.Keys.ToArray()
            }
        };
    }

    private static string ExtractOutputText(string responseJson)
    {
        using var document = JsonDocument.Parse(responseJson);
        var root = document.RootElement;

        if (root.TryGetProperty("output_text", out var directOutput) && directOutput.ValueKind == JsonValueKind.String)
        {
            return directOutput.GetString() ?? string.Empty;
        }

        if (root.TryGetProperty("output", out var output) && output.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in output.EnumerateArray())
            {
                if (!item.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                foreach (var contentItem in content.EnumerateArray())
                {
                    if (contentItem.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
                    {
                        return text.GetString() ?? string.Empty;
                    }
                }
            }
        }

        throw new ExternalServiceException("OpenAI response did not include output text.");
    }

    private static AiAnalysisDto ToDto(AiAnalysis analysis)
    {
        return new AiAnalysisDto(
            analysis.Id,
            analysis.LeadId,
            analysis.QuizId,
            analysis.InitialScore,
            analysis.LeadProfile,
            analysis.MainPain,
            analysis.AwarenessLevel,
            analysis.ProbableObjections,
            analysis.PersonalizedRecommendation,
            analysis.ShortSalesCopy,
            analysis.PersuasiveHeadline,
            analysis.FinalCta,
            analysis.RecommendedProduct,
            analysis.CreatedAt);
    }

    private static string GetInitialSegment(int score)
    {
        return score switch
        {
            <= 8 => "Curious beginner",
            <= 16 => "Problem aware",
            <= 24 => "Solution aware",
            _ => "Ready to buy"
        };
    }

    private static string Truncate(string value, int maxLength)
    {
        return value.Length <= maxLength ? value : value[..maxLength];
    }

    private sealed record OpenAiAnalysisResponse
    {
        [JsonPropertyName("lead_profile")]
        public string LeadProfile { get; init; } = string.Empty;

        [JsonPropertyName("main_pain")]
        public string MainPain { get; init; } = string.Empty;

        [JsonPropertyName("awareness_level")]
        public string AwarenessLevel { get; init; } = string.Empty;

        [JsonPropertyName("probable_objections")]
        public IReadOnlyList<string> ProbableObjections { get; init; } = Array.Empty<string>();

        [JsonPropertyName("personalized_recommendation")]
        public string PersonalizedRecommendation { get; init; } = string.Empty;

        [JsonPropertyName("short_sales_copy")]
        public string ShortSalesCopy { get; init; } = string.Empty;

        [JsonPropertyName("persuasive_headline")]
        public string PersuasiveHeadline { get; init; } = string.Empty;

        [JsonPropertyName("final_cta")]
        public string FinalCta { get; init; } = string.Empty;

        [JsonPropertyName("recommended_product")]
        public string RecommendedProduct { get; init; } = string.Empty;
    }
}
