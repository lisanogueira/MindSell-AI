# MindSell AI

MindSell AI é uma API em ASP.NET Core para quizzes inteligentes de venda de produto digital. O lead responde perguntas, a plataforma calcula uma pontuação inicial, envia o contexto para a OpenAI e salva uma análise com perfil emocional/comportamental, dores, objeções, copy de venda e oferta personalizada.

## Stack

- .NET 8 / ASP.NET Core Web API
- Clean Architecture: API, Application, Domain, Infrastructure
- Entity Framework Core
- PostgreSQL com Docker Compose
- Autenticação JWT para rotas administrativas
- BCrypt para hash de senha
- OpenAI Responses API com Structured Outputs
- FluentValidation
- Serilog
- Swagger com suporte a Bearer token
- Rate limit no endpoint de IA
- Testes unitários com xUnit

## Arquitetura

```text
MindSellAI
├── src
│   ├── MindSellAI.Api
│   │   ├── Controllers
│   │   ├── Middleware
│   │   └── Program.cs
│   ├── MindSellAI.Application
│   │   ├── DTOs
│   │   ├── Interfaces
│   │   ├── Services
│   │   └── Validators
│   ├── MindSellAI.Domain
│   │   ├── Entities
│   │   └── Enums
│   └── MindSellAI.Infrastructure
│       ├── AI
│       ├── Persistence
│       ├── Repositories
│       └── Security
└── tests
    └── MindSellAI.Tests
```

Fluxo principal:

```text
Lead -> QuizResponses -> InitialScore -> IAiAnalysisService -> OpenAI Responses API
     -> AiAnalysis salva no banco -> ProductOffer personalizada -> Dashboard administrativo
```

## Pré-requisitos

- .NET SDK 8.0 ou superior
- Docker e Docker Compose
- Chave da OpenAI em `OPENAI_API_KEY`

> A chave nunca fica no código. Use variável de ambiente, `.env` local ou secret manager.

## Rodando com Docker Compose

1. Crie um `.env` baseado no exemplo:

```bash
cp .env.example .env
```

2. Preencha:

```env
OPENAI_API_KEY=sk-...
JWT_SECRET=change-this-super-secret-key-with-at-least-32-characters
```

3. Suba API e PostgreSQL:

```bash
docker compose up --build
```

4. Abra o Swagger:

```text
http://localhost:8080/swagger
```

No Compose, a API aplica migrations e executa o seed inicial automaticamente.

## Rodando localmente

Suba apenas o banco:

```bash
docker compose up -d postgres
```

Configure variáveis:

```powershell
$env:OPENAI_API_KEY="sk-..."
$env:JWT_SECRET="change-this-super-secret-key-with-at-least-32-characters"
```

Restaure, aplique migrations e rode:

```bash
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/MindSellAI.Infrastructure --startup-project src/MindSellAI.Api
dotnet run --project src/MindSellAI.Api
```

Swagger local:

```text
https://localhost:5001/swagger
```

## Comandos úteis

Criar migration nova:

```bash
dotnet ef migrations add NomeDaMigration --project src/MindSellAI.Infrastructure --startup-project src/MindSellAI.Api
```

Aplicar migrations:

```bash
dotnet ef database update --project src/MindSellAI.Infrastructure --startup-project src/MindSellAI.Api
```

Rodar testes:

```bash
dotnet test
```

## Endpoints

```text
POST /api/auth/register
POST /api/auth/login

POST /api/quizzes              JWT Admin
GET  /api/quizzes
GET  /api/quizzes/{id}

POST /api/leads
GET  /api/leads/{id}           JWT Admin

POST /api/quiz-responses
GET  /api/quiz-responses/lead/{leadId}  JWT Admin

POST /api/ai/analyze/{leadId}  JWT Admin + rate limit
GET  /api/ai/analysis/{leadId} JWT Admin

POST /api/offers               JWT Admin
GET  /api/offers/lead/{leadId}

GET  /api/dashboard/summary                 JWT Admin
GET  /api/dashboard/total-leads             JWT Admin
GET  /api/dashboard/quizzes-answered        JWT Admin
GET  /api/dashboard/main-pains              JWT Admin
GET  /api/dashboard/recommended-products    JWT Admin
GET  /api/dashboard/conversion-rate         JWT Admin
```

## Exemplos para Swagger

### Registrar admin

```json
{
  "name": "Admin MindSell",
  "email": "admin@mindsell.ai",
  "password": "Password1"
}
```

### Login

```json
{
  "email": "admin@mindsell.ai",
  "password": "Password1"
}
```

Copie o `token`, clique em **Authorize** no Swagger e cole o JWT.

### Criar lead

```json
{
  "name": "Helena Costa",
  "email": "helena@example.com",
  "phone": "+55 11 99999-9999",
  "source": "landing-page"
}
```

### Criar quiz administrativo

```json
{
  "title": "Diagnóstico de Consciência de Compra",
  "slug": "diagnostico-consciencia-compra",
  "description": "Quiz para mapear dores, consciência e objeções antes da oferta.",
  "questions": [
    {
      "text": "Qual é sua maior dificuldade hoje?",
      "sortOrder": 1,
      "type": 1,
      "answerOptions": [
        {
          "text": "Não sei o que vender",
          "score": 2,
          "emotionalTag": "confusao",
          "sortOrder": 1
        },
        {
          "text": "Tenho oferta, mas não vendo com consistência",
          "score": 5,
          "emotionalTag": "frustracao",
          "sortOrder": 2
        }
      ]
    }
  ]
}
```

### Responder quiz

Use os IDs retornados por `GET /api/quizzes`. A API exige uma resposta para cada pergunta do quiz.

```json
{
  "leadId": "00000000-0000-0000-0000-000000000000",
  "quizId": "00000000-0000-0000-0000-000000000000",
  "answers": [
    {
      "questionId": "00000000-0000-0000-0000-000000000000",
      "answerOptionId": "00000000-0000-0000-0000-000000000000"
    },
    {
      "questionId": "11111111-1111-1111-1111-111111111111",
      "answerOptionId": "11111111-1111-1111-1111-111111111111"
    },
    {
      "questionId": "22222222-2222-2222-2222-222222222222",
      "answerOptionId": "22222222-2222-2222-2222-222222222222"
    },
    {
      "questionId": "33333333-3333-3333-3333-333333333333",
      "answerOptionId": "33333333-3333-3333-3333-333333333333"
    }
  ]
}
```

### Gerar análise com IA

```text
POST /api/ai/analyze/{leadId}
Authorization: Bearer {token}
```

A IA retorna e salva:

```json
{
  "leadProfile": "Lead pragmático, orientado a clareza e com urgência moderada.",
  "mainPain": "Falta de previsibilidade nas vendas",
  "awarenessLevel": "Solution aware",
  "probableObjections": ["medo de não aplicar", "dúvida sobre suporte"],
  "personalizedRecommendation": "Plano guiado com passos semanais...",
  "shortSalesCopy": "Você não precisa de mais teoria...",
  "persuasiveHeadline": "Transforme tentativa em método de venda",
  "finalCta": "Quero receber meu plano personalizado",
  "recommendedProduct": "MindSell Launch Kit"
}
```

## Integração OpenAI

O serviço `IAiAnalysisService` é implementado por `OpenAiAnalysisService` em `Infrastructure/AI`. Ele usa:

- endpoint `POST https://api.openai.com/v1/responses`
- `text.format` com `type = json_schema`
- modelo configurável em `OpenAI:Model`
- chave via `OPENAI_API_KEY`

Referências oficiais:

- [Text generation](https://developers.openai.com/api/docs/guides/text)
- [Structured outputs](https://developers.openai.com/api/docs/guides/structured-outputs)
- [Responses API](https://developers.openai.com/api/reference/resources/responses)

## Seed inicial

Ao iniciar com `Seed:ApplyOnStartup=true`, a API cria o quiz:

```text
Diagnostico MindSell para Produto Digital
slug: mindset-vendas-digitais
```

Ele já vem com perguntas, opções, pontuações e tags emocionais.

## Segurança

- JWT com issuer/audience configuráveis
- Senhas com BCrypt
- CORS configurado
- Validação de entrada com FluentValidation
- Middleware global de erro com `ProblemDetails`
- Rate limit de 5 requisições por minuto em `/api/ai/analyze/{leadId}`
- Chaves e secrets por variável de ambiente

## Observações de produção

- Proteja `POST /api/auth/register` ou mova criação de admin para seed/control plane.
- Troque `JWT_SECRET` por secret manager.
- Considere idempotência e fila para análise de IA se o volume crescer.
- Registre eventos de conversão reais para substituir a taxa simulada.
