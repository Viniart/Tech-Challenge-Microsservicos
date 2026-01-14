# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar solution e csproj files
COPY ["TechChallenge.Microservices.sln", "./"]
COPY ["Compartilhado/Compartilhado/Compartilhado.csproj", "Compartilhado/Compartilhado/"]
COPY ["Servicos/ProdutoService/Api/Api.csproj", "Servicos/ProdutoService/Api/"]
COPY ["Servicos/ProdutoService/Core/Core.csproj", "Servicos/ProdutoService/Core/"]
COPY ["Servicos/ProdutoService/Infrastructure/Infrastructure.csproj", "Servicos/ProdutoService/Infrastructure/"]

# Restore
RUN dotnet restore "Servicos/ProdutoService/Api/Api.csproj"

# Copy everything
COPY . .

# Build
WORKDIR "/src/Servicos/ProdutoService/Api"
RUN dotnet build "Api.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Api.dll"]
