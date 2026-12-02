FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Packages.props ./
COPY src/TemplateDotNetProject/TemplateDotNetProject.csproj src/TemplateDotNetProject/
RUN dotnet restore src/TemplateDotNetProject/TemplateDotNetProject.csproj

COPY src/TemplateDotNetProject/ src/TemplateDotNetProject/
WORKDIR /src/src/TemplateDotNetProject
RUN dotnet publish TemplateDotNetProject.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_EnableDiagnostics=0 \
    TZ=UTC

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .
USER app
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
  CMD curl -fsS http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "TemplateDotNetProject.dll"]
