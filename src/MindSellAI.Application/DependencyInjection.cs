using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Application.Services;

namespace MindSellAI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IQuizService, QuizService>();
        services.AddScoped<ILeadService, LeadService>();
        services.AddScoped<IQuizResponseService, QuizResponseService>();
        services.AddScoped<IProductOfferService, ProductOfferService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
