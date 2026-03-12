FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["src/EShop.WebSpa/EShop.WebSpa.csproj", "src/EShop.WebSpa/"]
COPY ["src/EShop.Contracts/EShop.Contracts.csproj", "src/EShop.Contracts/"]
COPY ["Directory.Build.props", "."]
COPY ["NuGet.Config", "."]
RUN dotnet restore "src/EShop.WebSpa/EShop.WebSpa.csproj"
COPY src/EShop.WebSpa/ src/EShop.WebSpa/
COPY src/EShop.Contracts/ src/EShop.Contracts/
RUN dotnet publish "src/EShop.WebSpa/EShop.WebSpa.csproj" -c Release -o /app/publish

FROM nginx:alpine AS final
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
COPY src/EShop.WebSpa/nginx.conf /etc/nginx/nginx.conf
EXPOSE 80
