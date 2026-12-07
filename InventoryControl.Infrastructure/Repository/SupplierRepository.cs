using InventoryControl.Domain.Model;
using InventoryControl.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryControl.Infrastructure.Repository;

public class SupplierRepository : IRepository<Supplier>
{
    private readonly Context _context;

    public SupplierRepository(Context context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<List<Supplier>> GetAllAsync()
        => await _context.Suppliers.Include(s => s.Products).OrderBy(s => s.Name).ToListAsync();

    public async Task<Supplier?> GetByIdAsync(Guid id)
        => await _context.Suppliers.Include(s => s.Products).FirstOrDefaultAsync(s => s.Id == id);

    public async Task<Supplier?> GetByNameAsync(string name)
        => await _context.Suppliers.FirstOrDefaultAsync(s => s.Name == name);

    public async Task<Supplier> AddAsync(Supplier supplier)
    {
        if (supplier.Id == Guid.Empty) supplier.Id = Guid.NewGuid();
        supplier.Products.Clear();
        supplier.PurchaseOrders.Clear();
        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<bool> UpdateAsync(Supplier supplier)
    {
        var exist = await _context.Suppliers.FindAsync(supplier.Id);
        if (exist is null) return false;
        exist.Name = supplier.Name;
        exist.Phone = supplier.Phone;
        exist.Email = supplier.Email;
        exist.Note = supplier.Note;
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>Удаляет поставщика. Нельзя удалить, если у него есть заказы.</summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier is null) return false;
        if (await _context.PurchaseOrders.AnyAsync(o => o.SupplierId == id))
            throw new InvalidOperationException("У поставщика есть заказы. Сначала удалите их.");
        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();
        return true;
    }
}
