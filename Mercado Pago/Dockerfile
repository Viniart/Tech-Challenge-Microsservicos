FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
ARG BUILD_CONFIGURATION=Release
WORKDIR /app

COPY ["/Tech Challenge - Hexagonal.sln", "."]
COPY ["Api/Api.csproj", "Api/"]
COPY ["Core/Core.csproj", "Core/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
COPY ["Mercado Pago/Mercado Pago.csproj", "Mercado Pago/"]

RUN dotnet restore "Tech Challenge - Hexagonal.sln"

COPY . .

WORKDIR "/app/Mercado Pago"
RUN dotnet publish "Mercado Pago.csproj" -c $BUILD_CONFIGURATION -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build-env /app/publish .

EXPOSE 8080
EXPOSE 8081
ENTRYPOINT ["dotnet", "Mercado Pago.dll"]