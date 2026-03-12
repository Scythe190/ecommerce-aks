using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using EShop.InventoryApi.Data;
using EShop.InventoryApi.Endpoints;
using EShop.InventoryApi.Workers;
using EShop.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceDefaults();

builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("InventoryDb")));

builder.Services.AddSingleton(sp =>
{
    var connectionString = builder.Configuration["ServiceBus:ConnectionString"] ?? "";
    return new ServiceBusClient(connectionString);
});

builder.Services.AddHostedService<PaymentCompletedHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapDefaultEndpoints();
app.MapInventoryEndpoints();

app.Run();
