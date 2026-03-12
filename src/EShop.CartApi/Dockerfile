FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["src/EShop.CartApi/EShop.CartApi.csproj", "src/EShop.CartApi/"]
COPY ["src/EShop.Contracts/EShop.Contracts.csproj", "src/EShop.Contracts/"]
COPY ["src/EShop.ServiceDefaults/EShop.ServiceDefaults.csproj", "src/EShop.ServiceDefaults/"]
COPY ["Directory.Build.props", "."]
COPY ["NuGet.Config", "."]
RUN dotnet restore "src/EShop.CartApi/EShop.CartApi.csproj"
COPY src/EShop.CartApi/ src/EShop.CartApi/
COPY src/EShop.Contracts/ src/EShop.Contracts/
COPY src/EShop.ServiceDefaults/ src/EShop.ServiceDefaults/
RUN dotnet publish "src/EShop.CartApi/EShop.CartApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EShop.CartApi.dll"]
