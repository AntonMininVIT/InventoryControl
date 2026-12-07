using InventoryControl.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace InventoryControl.Infrastructure.Data;

/// <summary>Применяет миграции и заполняет пустую базу демонстрационными данными.</summary>
public static class DbInitializer
{
    public static void Initialize(Context context)
    {
        context.Database.Migrate();
        if (context.Suppliers.Any()) return;

        var textile = new Supplier { Id = Guid.NewGuid(), Name = "ООО «ТекстильОпт»", Phone = "+7 812 000-00-01", Email = "opt@textile.example" };
        var home = new Supplier { Id = Guid.NewGuid(), Name = "ИП Смирнов (товары для дома)", Phone = "+7 812 000-00-02", Email = "smirnov@home.example" };

        var products = new[]
        {
            new Product { Id = Guid.NewGuid(), Article = "TS-001", Name = "Футболка хлопковая", Stock = 120, LeadTimeDays = 14, SafetyStock = 20, Supplier = textile },
            new Product { Id = Guid.NewGuid(), Article = "TS-002", Name = "Худи с капюшоном", Stock = 35, LeadTimeDays = 21, SafetyStock = 10, Supplier = textile },
            new Product { Id = Guid.NewGuid(), Article = "HM-010", Name = "Кружка керамическая", Stock = 200, LeadTimeDays = 7, SafetyStock = 15, Supplier = home },
            new Product { Id = Guid.NewGuid(), Article = "HM-011", Name = "Плед флисовый", Stock = 12, LeadTimeDays = 10, SafetyStock = 5, Supplier = home },
        };
        // Демонстрационные средние продажи в день для каждого товара
        int[] perDay = { 5, 2, 3, 1 };

        var today = DateOnly.FromDateTime(DateTime.Today);
        var rnd = new Random(42);
        for (int i = 0; i < products.Length; i++)
            for (int day = 1; day <= 30; day++)
                products[i].Sales.Add(new Sale
                {
                    Id = Guid.NewGuid(),
                    Date = today.AddDays(-day + 1),
                    Quantity = Math.Max(0, perDay[i] + rnd.Next(-1, 2))
                });

        context.Suppliers.AddRange(textile, home);
        context.Products.AddRange(products);
        context.PurchaseOrders.Add(new PurchaseOrder
        {
            Id = Guid.NewGuid(), Supplier = textile, Product = products[1],
            OrderDate = today.AddDays(-3), Quantity = 50, Status = OrderStatus.Sent
        });
        context.SaveChanges();
    }
}
