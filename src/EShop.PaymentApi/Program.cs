using Microsoft.EntityFrameworkCore;
using EShop.PaymentApi.Data;
using EShop.PaymentApi.Endpoints;
using EShop.PaymentApi.Services;
using EShop.PaymentApi.Workers;
using EShop.Contracts.Messaging;
using EShop.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceDefaults();

builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrdersDb")));

if (builder.Configuration.GetValue<bool>("ServiceBus:UseInMemory"))
{
    builder.Services.AddSingleton<IMessageBus, InMemoryMessageBus>();
}
else
{
    var connectionString = builder.Configuration["ServiceBus:ConnectionString"] ?? "";
    builder.Services.AddSingleton<IMessageBus>(new ServiceBusMessageBus(connectionString));
}

builder.Services.AddSingleton<PaymentProcessor>();
builder.Services.AddHostedService<OrderPlacedHandler>();

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
    try { await db.Database.EnsureCreatedAsync(); }
    catch (Exception ex) { app.Logger.LogWarning(ex, "Database creation skipped (may already exist)"); }
}

app.MapOpenApi();
app.UseCors();
app.MapDefaultEndpoints();
app.MapPaymentEndpoints();

app.Run();
