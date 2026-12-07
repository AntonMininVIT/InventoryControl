namespace InventoryControl.Domain.Model;

/// <summary>Поставщик товаров.</summary>
public class Supplier
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;

    /// <summary>Товары поставщика (1..*).</summary>
    public List<Product> Products { get; set; } = new();
    /// <summary>Заказы поставщику (0..*).</summary>
    public List<PurchaseOrder> PurchaseOrders { get; set; } = new();
}
