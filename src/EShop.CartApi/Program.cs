using EShop.CartApi.Endpoints;
using EShop.CartApi.Services;
using EShop.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceDefaults();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:ConnectionString"] ?? "localhost:6379";
    options.InstanceName = "cart:";
});

builder.Services.AddSingleton<CartService>();
builder.Services.AddHttpClient();

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.MapOpenApi();
app.UseCors();
app.MapDefaultEndpoints();
app.MapCartEndpoints();

app.Run();
