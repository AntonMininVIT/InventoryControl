namespace InventoryControl.Domain.Model;

/// <summary>Товар на складе продавца.</summary>
public class Product
{
    public Guid Id { get; set; }
    /// <summary>Артикул продавца.</summary>
    public string Article { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    /// <summary>Текущий остаток, шт.</summary>
    public int Stock { get; set; }
    /// <summary>Срок поставки L, дней.</summary>
    public int LeadTimeDays { get; set; }
    /// <summary>Страховой запас SS, шт. (задаёт продавец).</summary>
    public int SafetyStock { get; set; }

    public Guid? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public List<Sale> Sales { get; set; } = new();
    public List<PurchaseOrder> PurchaseOrders { get; set; } = new();

    /// <summary>Средние продажи в день d за последние <paramref name="days"/> дней до <paramref name="today"/>.</summary>
    public double AverageDailySales(DateOnly today, int days = 30)
    {
        if (days <= 0) throw new ArgumentOutOfRangeException(nameof(days));
        var from = today.AddDays(-days);
        var sold = Sales.Where(s => s.Date > from && s.Date <= today).Sum(s => s.Quantity);
        return (double)sold / days;
    }

    /// <summary>Точка заказа ROP = d · L + SS (классическая формула).</summary>
    public int ReorderPoint(DateOnly today, int days = 30)
        => (int)Math.Ceiling(AverageDailySales(today, days) * LeadTimeDays) + SafetyStock;

    /// <summary>Пора заказывать: остаток не выше точки заказа.</summary>
    public bool NeedsReorder(DateOnly today, int days = 30) => Stock <= ReorderPoint(today, days);
}
