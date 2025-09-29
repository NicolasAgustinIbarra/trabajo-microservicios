# Etapa 1: build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Frontend.Web/Frontend.Web.csproj", "src/Frontend.Web/"]
COPY ["src/Frontend.Application/Frontend.Application.csproj", "src/Frontend.Application/"]
COPY ["src/Frontend.Domain/Frontend.Domain.csproj", "src/Frontend.Domain/"]
COPY ["src/Frontend.Persistence/Frontend.Persistence.csproj", "src/Frontend.Persistence/"]

RUN dotnet restore "src/Frontend.Web/Frontend.Web.csproj"

COPY . .
WORKDIR /src/src/Frontend.Web
RUN dotnet publish -c Release -o /app/publish

# Etapa 2: runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Frontend.Web.dll"]
