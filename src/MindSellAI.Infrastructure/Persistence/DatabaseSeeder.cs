using Microsoft.EntityFrameworkCore;
using MindSellAI.Domain.Entities;
using MindSellAI.Domain.Enums;

namespace MindSellAI.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken)
    {
        var exists = await dbContext.Quizzes.AnyAsync(x => x.Slug == "mindset-vendas-digitais", cancellationToken);
        if (exists)
        {
            return;
        }

        var quiz = new Quiz
        {
            Title = "Diagnostico MindSell para Produto Digital",
            Slug = "mindset-vendas-digitais",
            Description = "Quiz inicial para identificar perfil emocional, dores e nivel de consciencia antes de recomendar uma oferta digital.",
            Questions = new List<Question>
            {
                new()
                {
                    Text = "Qual frase mais descreve seu momento atual?",
                    SortOrder = 1,
                    Type = QuestionType.SingleChoice,
                    AnswerOptions = new List<AnswerOption>
                    {
                        new() { Text = "Tenho vontade de mudar, mas ainda nao sei por onde comecar.", Score = 2, EmotionalTag = "confusao", SortOrder = 1 },
                        new() { Text = "Ja tentei algumas estrategias, mas nao consegui constancia.", Score = 4, EmotionalTag = "frustracao", SortOrder = 2 },
                        new() { Text = "Sei o que preciso, so quero um plano claro para acelerar.", Score = 6, EmotionalTag = "prontidao", SortOrder = 3 }
                    }
                },
                new()
                {
                    Text = "O que mais trava sua decisao de investir em uma solucao hoje?",
                    SortOrder = 2,
                    Type = QuestionType.SingleChoice,
                    AnswerOptions = new List<AnswerOption>
                    {
                        new() { Text = "Medo de comprar e nao aplicar.", Score = 2, EmotionalTag = "medo_de_execucao", SortOrder = 1 },
                        new() { Text = "Duvida se funciona para minha realidade.", Score = 3, EmotionalTag = "ceticismo", SortOrder = 2 },
                        new() { Text = "Quero sentir que existe suporte e caminho passo a passo.", Score = 5, EmotionalTag = "necessidade_de_suporte", SortOrder = 3 }
                    }
                },
                new()
                {
                    Text = "Quando voce imagina o resultado ideal, o que pesa mais?",
                    SortOrder = 3,
                    Type = QuestionType.SingleChoice,
                    AnswerOptions = new List<AnswerOption>
                    {
                        new() { Text = "Ter clareza e parar de me sentir perdido.", Score = 3, EmotionalTag = "clareza", SortOrder = 1 },
                        new() { Text = "Vender com mais confianca e previsibilidade.", Score = 5, EmotionalTag = "seguranca", SortOrder = 2 },
                        new() { Text = "Escalar com um metodo que eu consiga repetir.", Score = 7, EmotionalTag = "crescimento", SortOrder = 3 }
                    }
                },
                new()
                {
                    Text = "Qual seu nivel de urgencia para resolver isso?",
                    SortOrder = 4,
                    Type = QuestionType.SingleChoice,
                    AnswerOptions = new List<AnswerOption>
                    {
                        new() { Text = "Estou pesquisando com calma.", Score = 1, EmotionalTag = "curiosidade", SortOrder = 1 },
                        new() { Text = "Quero resolver nas proximas semanas.", Score = 4, EmotionalTag = "urgencia_moderada", SortOrder = 2 },
                        new() { Text = "Preciso resolver agora porque estou perdendo oportunidades.", Score = 8, EmotionalTag = "alta_urgencia", SortOrder = 3 }
                    }
                }
            }
        };

        await dbContext.Quizzes.AddAsync(quiz, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
