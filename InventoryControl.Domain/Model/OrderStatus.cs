namespace InventoryControl.Domain.Model;

/// <summary>Статус заказа поставщику.</summary>
public enum OrderStatus
{
    Created = 0,
    Sent = 1,
    Received = 2,
    Cancelled = 3
}
