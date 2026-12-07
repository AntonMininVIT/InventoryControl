using System.Text.Json.Serialization;
using InventoryControl.Domain.Model;
using InventoryControl.Infrastructure.Data;
using InventoryControl.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// База данных SQLite: файл inventory.db рядом с проектом API
builder.Services.AddDbContext<Context>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Репозитории (паттерн «Репозиторий»)
builder.Services.AddScoped<SupplierRepository>();
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<SaleRepository>();
builder.Services.AddScoped<PurchaseOrderRepository>();

builder.Services.AddControllers().AddJsonOptions(o =>
{
    // Связи товар ↔ продажи ↔ поставщик не должны зацикливать JSON
    o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    DbInitializer.Initialize(scope.ServiceProvider.GetRequiredService<Context>());
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
