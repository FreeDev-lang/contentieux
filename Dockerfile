FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
RUN mkdir -p /var/app/uploads /var/app/backups && \
    apt-get update && apt-get install -y postgresql-client curl && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Contentieux.sln", "."]
COPY ["src/Contentieux.API/Contentieux.API.csproj", "src/Contentieux.API/"]
COPY ["src/Contentieux.Application/Contentieux.Application.csproj", "src/Contentieux.Application/"]
COPY ["src/Contentieux.Domain/Contentieux.Domain.csproj", "src/Contentieux.Domain/"]
COPY ["src/Contentieux.Infrastructure/Contentieux.Infrastructure.csproj", "src/Contentieux.Infrastructure/"]
RUN dotnet restore "Contentieux.sln"
COPY . .
WORKDIR "/src/src/Contentieux.API"
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Contentieux.API.dll"]
