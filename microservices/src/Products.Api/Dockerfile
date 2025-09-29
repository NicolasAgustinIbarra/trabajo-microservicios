FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar archivos de proyecto
COPY ["src/Products.Api/Products.Api.csproj", "src/Products.Api/"]
COPY ["src/Products.Application/Products.Application.csproj", "src/Products.Application/"]
COPY ["src/Products.Domain/Products.Domain.csproj", "src/Products.Domain/"]
COPY ["src/Products.Persistence/Products.Persistence.csproj", "src/Products.Persistence/"]

# Restaurar dependencias
RUN dotnet restore "src/Products.Api/Products.Api.csproj"

# Copiar código fuente
COPY . .
WORKDIR "/src/src/Products.Api"

# Build
RUN dotnet build "Products.Api.csproj" -c Release -o /app/build

# Publicar
FROM build AS publish
RUN dotnet publish "Products.Api.csproj" -c Release -o /app/publish

# Imagen final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Products.Api.dll"]