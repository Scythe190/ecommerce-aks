using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using EShop.PaymentApi.Data;
using EShop.PaymentApi.Endpoints;
using EShop.PaymentApi.Services;
using EShop.PaymentApi.Workers;
using EShop.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceDefaults();

builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrdersDb")));

builder.Services.AddSingleton(sp =>
{
    var connectionString = builder.Configuration["ServiceBus:ConnectionString"] ?? "";
    return new ServiceBusClient(connectionString);
});

builder.Services.AddSingleton<PaymentProcessor>();
builder.Services.AddHostedService<OrderPlacedHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapDefaultEndpoints();
app.MapPaymentEndpoints();

app.Run();
