FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Packages.props ./
COPY src/TemplateDotNetProject.Migrator/TemplateDotNetProject.Migrator.csproj src/TemplateDotNetProject.Migrator/
RUN dotnet restore src/TemplateDotNetProject.Migrator/TemplateDotNetProject.Migrator.csproj

COPY src/TemplateDotNetProject.Migrator/ src/TemplateDotNetProject.Migrator/
WORKDIR /src/src/TemplateDotNetProject.Migrator
RUN dotnet publish TemplateDotNetProject.Migrator.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TemplateDotNetProject.Migrator.dll", "migrate"]
