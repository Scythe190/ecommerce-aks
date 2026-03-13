using Microsoft.Azure.Cosmos;
using EShop.CatalogApi.Endpoints;
using EShop.CatalogApi.Services;
using EShop.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceDefaults();

var useInMemory = string.Equals(builder.Configuration["CosmosDb:UseInMemory"], "true", StringComparison.OrdinalIgnoreCase);

if (useInMemory)
{
    builder.Services.AddSingleton<ICatalogRepository, InMemoryCatalogRepository>();
}
else
{
    builder.Services.AddSingleton(sp =>
    {
        var endpoint = builder.Configuration["CosmosDb:Endpoint"] ?? "https://localhost:8081";
        var key = builder.Configuration["CosmosDb:Key"] ?? "";
        return new CosmosClient(endpoint, key, new CosmosClientOptions
        {
            SerializerOptions = new CosmosSerializationOptions
            {
                PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
            }
        });
    });
    builder.Services.AddSingleton<ICatalogRepository, CatalogRepository>();
}

builder.Services.AddSingleton<CachedCatalogRepository>();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:ConnectionString"] ?? "localhost:6379";
    options.InstanceName = "catalog:";
});

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.MapOpenApi();
app.UseCors();
app.MapDefaultEndpoints();
app.MapCatalogEndpoints();

app.Run();
