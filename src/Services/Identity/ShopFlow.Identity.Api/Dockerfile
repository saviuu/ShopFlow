FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first for better layer caching
COPY src/BuildingBlocks/ShopFlow.Shared/ShopFlow.Shared.csproj BuildingBlocks/ShopFlow.Shared/
COPY src/BuildingBlocks/ShopFlow.MessageBus/ShopFlow.MessageBus.csproj BuildingBlocks/ShopFlow.MessageBus/
COPY src/Services/Identity/ShopFlow.Identity.Api/ShopFlow.Identity.Api.csproj Services/Identity/ShopFlow.Identity.Api/

WORKDIR /src/Services/Identity/ShopFlow.Identity.Api
RUN dotnet restore

# Copy everything and build
WORKDIR /src
COPY src/BuildingBlocks/ BuildingBlocks/
COPY src/Services/Identity/ Services/Identity/

WORKDIR /src/Services/Identity/ShopFlow.Identity.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ShopFlow.Identity.Api.dll"]
