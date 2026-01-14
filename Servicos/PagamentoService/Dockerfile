# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar solution e csproj files
COPY ["TechChallenge.Microservices.sln", "./"]
COPY ["Compartilhado/Compartilhado/Compartilhado.csproj", "Compartilhado/Compartilhado/"]
COPY ["Servicos/PagamentoService/Api/Api.csproj", "Servicos/PagamentoService/Api/"]
COPY ["Servicos/PagamentoService/Core/Core.csproj", "Servicos/PagamentoService/Core/"]
COPY ["Servicos/PagamentoService/Infrastructure/Infrastructure.csproj", "Servicos/PagamentoService/Infrastructure/"]

# Restore
RUN dotnet restore "Servicos/PagamentoService/Api/Api.csproj"

# Copy everything
COPY . .

# Build
WORKDIR "/src/Servicos/PagamentoService/Api"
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
