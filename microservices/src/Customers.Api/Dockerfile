# Ver imagen base runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# Imagen para build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar archivos de proyecto
COPY ["src/Customers.Api/Customers.Api.csproj", "src/Customers.Api/"]
COPY ["src/Customers.Application/Customers.Application.csproj", "src/Customers.Application/"]
COPY ["src/Customers.Domain/Customers.Domain.csproj", "src/Customers.Domain/"]
COPY ["src/Customers.Persistence/Customers.Persistence.csproj", "src/Customers.Persistence/"]

# Restaurar dependencias
RUN dotnet restore "src/Customers.Api/Customers.Api.csproj"

# Copiar código fuente
COPY . .
WORKDIR "/src/src/Customers.Api"

# Build de la aplicación
RUN dotnet build "Customers.Api.csproj" -c Release -o /app/build

# Publicar
FROM build AS publish
RUN dotnet publish "Customers.Api.csproj" -c Release -o /app/publish

# Imagen final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Customers.Api.dll"]