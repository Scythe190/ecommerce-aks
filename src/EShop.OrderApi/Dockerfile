FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["src/EShop.OrderApi/EShop.OrderApi.csproj", "src/EShop.OrderApi/"]
COPY ["src/EShop.Contracts/EShop.Contracts.csproj", "src/EShop.Contracts/"]
COPY ["src/EShop.ServiceDefaults/EShop.ServiceDefaults.csproj", "src/EShop.ServiceDefaults/"]
COPY ["Directory.Build.props", "."]
COPY ["NuGet.Config", "."]
RUN dotnet restore "src/EShop.OrderApi/EShop.OrderApi.csproj"
COPY src/EShop.OrderApi/ src/EShop.OrderApi/
COPY src/EShop.Contracts/ src/EShop.Contracts/
COPY src/EShop.ServiceDefaults/ src/EShop.ServiceDefaults/
RUN dotnet publish "src/EShop.OrderApi/EShop.OrderApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EShop.OrderApi.dll"]
