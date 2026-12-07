using InventoryControl.Domain.Model;
using InventoryControl.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryControl.Infrastructure.Repository;

public class PurchaseOrderRepository : IRepository<PurchaseOrder>
{
    private readonly Context _context;

    public PurchaseOrderRepository(Context context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<List<PurchaseOrder>> GetAllAsync()
        => await _context.PurchaseOrders.Include(o => o.Product).Include(o => o.Supplier)
                                        .OrderByDescending(o => o.OrderDate).ToListAsync();

    public async Task<PurchaseOrder?> GetByIdAsync(Guid id)
        => await _context.PurchaseOrders.Include(o => o.Product).Include(o => o.Supplier)
                                        .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<PurchaseOrder> AddAsync(PurchaseOrder order)
    {
        if (order.Id == Guid.Empty) order.Id = Guid.NewGuid();
        if (!await _context.Products.AnyAsync(p => p.Id == order.ProductId))
            throw new InvalidOperationException("Товар не найден.");
        if (!await _context.Suppliers.AnyAsync(s => s.Id == order.SupplierId))
            throw new InvalidOperationException("Поставщик не найден.");
        order.Product = null;
        order.Supplier = null;
        _context.PurchaseOrders.Add(order);
        await _context.SaveChangesAsync();
        if (order.Status == OrderStatus.Received)
            await AddToStockAsync(order.ProductId, order.Quantity);
        return order;
    }

    /// <summary>Изменяет заказ. При переходе в статус «Получен» количество добавляется к остатку товара.</summary>
    public async Task<bool> UpdateAsync(PurchaseOrder order)
    {
        var exist = await _context.PurchaseOrders.FindAsync(order.Id);
        if (exist is null) return false;
        bool becomesReceived = exist.Status != OrderStatus.Received && order.Status == OrderStatus.Received;
        exist.OrderDate = order.OrderDate;
        exist.Quantity = order.Quantity;
        exist.Status = order.Status;
        exist.ProductId = order.ProductId;
        exist.SupplierId = order.SupplierId;
        await _context.SaveChangesAsync();
        if (becomesReceived)
            await AddToStockAsync(order.ProductId, order.Quantity);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var order = await _context.PurchaseOrders.FindAsync(id);
        if (order is null) return false;
        _context.PurchaseOrders.Remove(order);
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task AddToStockAsync(Guid productId, int quantity)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product is null) return;
        product.Stock += quantity;
        await _context.SaveChangesAsync();
    }
}
