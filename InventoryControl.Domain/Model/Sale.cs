namespace InventoryControl.Domain.Model;

/// <summary>Продажа товара за день.</summary>
public class Sale
{
    public Guid Id { get; set; }
    public DateOnly Date { get; set; }
    /// <summary>Количество проданных единиц.</summary>
    public int Quantity { get; set; }

    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
}
