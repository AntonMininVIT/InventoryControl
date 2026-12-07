namespace InventoryControl.Domain.Model;

/// <summary>Заказ товара у поставщика.</summary>
public class PurchaseOrder
{
    public Guid Id { get; set; }
    public DateOnly OrderDate { get; set; }
    public int Quantity { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Created;

    public Guid SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public Guid ProductId { get; set; }
    public Product? Product { get; set; }

    /// <summary>Ожидаемая дата прихода = дата заказа + срок поставки товара.</summary>
    public DateOnly? ExpectedDate => Product is null ? null : OrderDate.AddDays(Product.LeadTimeDays);
}
