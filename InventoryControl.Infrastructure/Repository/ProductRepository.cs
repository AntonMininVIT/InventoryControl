using InventoryControl.Domain.Model;
using InventoryControl.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryControl.Infrastructure.Repository;

public class ProductRepository : IRepository<Product>
{
    private readonly Context _context;

    public ProductRepository(Context context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<List<Product>> GetAllAsync()
        => await _context.Products.Include(p => p.Supplier).Include(p => p.Sales)
                                  .OrderBy(p => p.Article).ToListAsync();

    public async Task<Product?> GetByIdAsync(Guid id)
        => await _context.Products.Include(p => p.Supplier).Include(p => p.Sales)
                                  .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Product?> GetByArticleAsync(string article)
        => await _context.Products.FirstOrDefaultAsync(p => p.Article == article);

    public async Task<Product> AddAsync(Product product)
    {
        if (product.Id == Guid.Empty) product.Id = Guid.NewGuid();
        if (await _context.Products.AnyAsync(p => p.Article == product.Article))
            throw new InvalidOperationException($"Товар с артикулом {product.Article} уже есть.");
        product.Supplier = null;
        product.Sales.Clear();
        product.PurchaseOrders.Clear();
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        var exist = await _context.Products.FindAsync(product.Id);
        if (exist is null) return false;
        if (await _context.Products.AnyAsync(p => p.Article == product.Article && p.Id != product.Id))
            throw new InvalidOperationException($"Товар с артикулом {product.Article} уже есть.");
        exist.Article = product.Article;
        exist.Name = product.Name;
        exist.Stock = product.Stock;
        exist.LeadTimeDays = product.LeadTimeDays;
        exist.SafetyStock = product.SafetyStock;
        exist.SupplierId = product.SupplierId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return false;
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }
}
