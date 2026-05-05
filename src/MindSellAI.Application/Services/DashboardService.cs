using MindSellAI.Application.DTOs.Dashboard;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Application.Interfaces.Services;

namespace MindSellAI.Application.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly ILeadRepository _leads;
    private readonly IQuizResponseRepository _quizResponses;
    private readonly IAiAnalysisRepository _analyses;
    private readonly IProductOfferRepository _offers;

    public DashboardService(
        ILeadRepository leads,
        IQuizResponseRepository quizResponses,
        IAiAnalysisRepository analyses,
        IProductOfferRepository offers)
    {
        _leads = leads;
        _quizResponses = quizResponses;
        _analyses = analyses;
        _offers = offers;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var totalLeads = await _leads.CountAsync(cancellationToken);
        var answeredQuizzes = await _quizResponses.CountDistinctSubmittedQuizzesAsync(cancellationToken);
        var topPains = await _analyses.GetTopMainPainsAsync(5, cancellationToken);
        var topProducts = await _analyses.GetTopRecommendedProductsAsync(5, cancellationToken);
        var totalOffers = await _offers.CountAsync(cancellationToken);
        var convertedOffers = await _offers.CountConvertedAsync(cancellationToken);

        var conversionRate = totalOffers == 0
            ? 0
            : Math.Round((decimal)convertedOffers / totalOffers * 100, 2);

        return new DashboardSummaryDto(totalLeads, answeredQuizzes, topPains, topProducts, conversionRate);
    }
}
