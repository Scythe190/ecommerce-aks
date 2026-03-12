FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["src/EShop.InventoryApi/EShop.InventoryApi.csproj", "src/EShop.InventoryApi/"]
COPY ["src/EShop.Contracts/EShop.Contracts.csproj", "src/EShop.Contracts/"]
COPY ["src/EShop.ServiceDefaults/EShop.ServiceDefaults.csproj", "src/EShop.ServiceDefaults/"]
COPY ["Directory.Build.props", "."]
COPY ["NuGet.Config", "."]
RUN dotnet restore "src/EShop.InventoryApi/EShop.InventoryApi.csproj"
COPY src/EShop.InventoryApi/ src/EShop.InventoryApi/
COPY src/EShop.Contracts/ src/EShop.Contracts/
COPY src/EShop.ServiceDefaults/ src/EShop.ServiceDefaults/
RUN dotnet publish "src/EShop.InventoryApi/EShop.InventoryApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EShop.InventoryApi.dll"]
