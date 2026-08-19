# Etapa 1: Compilación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copiar archivos de solución y proyectos para restaurar dependencias
COPY PruebaTecnicaInter.sln ./
COPY src/Domain/PruebaTecnicaInter.Domain.csproj src/Domain/
COPY src/Application/PruebaTecnicaInter.Application.csproj src/Application/
COPY src/Infrastructure/PruebaTecnicaInter.Infrastructure.csproj src/Infrastructure/
COPY src/Infrastructure.API/PruebaTecnicaInter.Infrastructure.API.csproj src/Infrastructure.API/
COPY tests/PruebaTecnicaInter.UnitTests/PruebaTecnicaInter.UnitTests.csproj tests/PruebaTecnicaInter.UnitTests/

RUN dotnet restore PruebaTecnicaInter.sln

# Copiar todo el código fuente y compilar
COPY . .
RUN dotnet publish src/Infrastructure.API/PruebaTecnicaInter.Infrastructure.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Imagen final de ejecución
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "PruebaTecnicaInter.Infrastructure.API.dll"]
