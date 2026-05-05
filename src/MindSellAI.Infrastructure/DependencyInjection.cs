using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Application.Interfaces.Security;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Application.Options;
using MindSellAI.Infrastructure.AI;
using MindSellAI.Infrastructure.Persistence;
using MindSellAI.Infrastructure.Persistence.Repositories;
using MindSellAI.Infrastructure.Security;

namespace MindSellAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.Configure<OpenAiOptions>(configuration.GetSection(OpenAiOptions.SectionName));
        services.PostConfigure<OpenAiOptions>(options =>
        {
            var envApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            if (!string.IsNullOrWhiteSpace(envApiKey))
            {
                options.ApiKey = envApiKey;
            }
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IQuizRepository, QuizRepository>();
        services.AddScoped<ILeadRepository, LeadRepository>();
        services.AddScoped<IQuizResponseRepository, QuizResponseRepository>();
        services.AddScoped<IAiAnalysisRepository, AiAnalysisRepository>();
        services.AddScoped<IProductOfferRepository, ProductOfferRepository>();

        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        services.AddHttpClient<IAiAnalysisService, OpenAiAnalysisService>(client =>
        {
            client.BaseAddress = new Uri("https://api.openai.com/v1/");
            client.Timeout = TimeSpan.FromSeconds(60);
        });

        return services;
    }
}
