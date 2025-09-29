FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar archivo de proyecto
COPY ["src/ApiGateway/ApiGateway.csproj", "src/ApiGateway/"]

# Restaurar dependencias
RUN dotnet restore "src/ApiGateway/ApiGateway.csproj"

# Copiar código fuente
COPY . .
WORKDIR "/src/src/ApiGateway"

# Build
RUN dotnet build "ApiGateway.csproj" -c Release -o /app/build

# Publicar
FROM build AS publish
RUN dotnet publish "ApiGateway.csproj" -c Release -o /app/publish

# Imagen final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ApiGateway.dll"]