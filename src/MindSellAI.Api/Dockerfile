FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["MindSellAI.sln", "."]
COPY ["Directory.Build.props", "."]
COPY ["src/MindSellAI.Domain/MindSellAI.Domain.csproj", "src/MindSellAI.Domain/"]
COPY ["src/MindSellAI.Application/MindSellAI.Application.csproj", "src/MindSellAI.Application/"]
COPY ["src/MindSellAI.Infrastructure/MindSellAI.Infrastructure.csproj", "src/MindSellAI.Infrastructure/"]
COPY ["src/MindSellAI.Api/MindSellAI.Api.csproj", "src/MindSellAI.Api/"]

RUN dotnet restore "src/MindSellAI.Api/MindSellAI.Api.csproj"
COPY . .
RUN dotnet publish "src/MindSellAI.Api/MindSellAI.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MindSellAI.Api.dll"]
