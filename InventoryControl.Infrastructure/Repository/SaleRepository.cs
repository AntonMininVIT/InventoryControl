using InventoryControl.Domain.Model;
using InventoryControl.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryControl.Infrastructure.Repository;

public class SaleRepository : IRepository<Sale>
{
    private readonly Context _context;

    public SaleRepository(Context context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<List<Sale>> GetAllAsync()
        => await _context.Sales.Include(s => s.Product)
                               .OrderByDescending(s => s.Date).ToListAsync();

    public async Task<Sale?> GetByIdAsync(Guid id)
        => await _context.Sales.Include(s => s.Product).FirstOrDefaultAsync(s => s.Id == id);

    public async Task<List<Sale>> GetByProductAsync(Guid productId)
        => await _context.Sales.Where(s => s.ProductId == productId)
                               .OrderByDescending(s => s.Date).ToListAsync();

    public async Task<Sale> AddAsync(Sale sale)
    {
        if (sale.Id == Guid.Empty) sale.Id = Guid.NewGuid();
        if (!await _context.Products.AnyAsync(p => p.Id == sale.ProductId))
            throw new InvalidOperationException("Товар не найден.");
        sale.Product = null;
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();
        return sale;
    }

    public async Task<bool> UpdateAsync(Sale sale)
    {
        var exist = await _context.Sales.FindAsync(sale.Id);
        if (exist is null) return false;
        exist.Date = sale.Date;
        exist.Quantity = sale.Quantity;
        exist.ProductId = sale.ProductId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var sale = await _context.Sales.FindAsync(id);
        if (sale is null) return false;
        _context.Sales.Remove(sale);
        await _context.SaveChangesAsync();
        return true;
    }
}
