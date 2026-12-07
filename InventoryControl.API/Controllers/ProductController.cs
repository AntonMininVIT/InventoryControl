using InventoryControl.Domain.Model;
using InventoryControl.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;

namespace InventoryControl.API.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly ProductRepository _repository;

    public ProductController(ProductRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Read: получить все записи.</summary>
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll()
        => Ok(await _repository.GetAllAsync());

    /// <summary>Read: получить запись по Id.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Product>> GetById(Guid id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    /// <summary>Create: добавить запись.</summary>
    [HttpPost]
    public async Task<ActionResult<Product>> Create(Product item)
    {
        try
        {
            var created = await _repository.AddAsync(item);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
    }

    /// <summary>Update: изменить запись.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, Product item)
    {
        if (id != item.Id) return BadRequest("Id в адресе и в теле запроса не совпадают.");
        try
        {
            return await _repository.UpdateAsync(item) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
    }

    /// <summary>Delete: удалить запись.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            return await _repository.DeleteAsync(id) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
    }

    /// <summary>Расчёт точки заказа ROP = d · L + SS по продажам за последние days дней.</summary>
    [HttpGet("{id:guid}/reorder-point")]
    public async Task<ActionResult<ReorderPointResult>> GetReorderPoint(Guid id, int days = 30)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product is null) return NotFound();
        if (days <= 0) return BadRequest("days должно быть больше 0.");
        var today = DateOnly.FromDateTime(DateTime.Today);
        return Ok(new ReorderPointResult(
            product.Id, product.Stock, product.AverageDailySales(today, days), product.LeadTimeDays,
            product.SafetyStock, product.ReorderPoint(today, days), product.NeedsReorder(today, days)));
    }
}

/// <summary>Результат расчёта точки заказа.</summary>
public record ReorderPointResult(Guid ProductId, int Stock, double AverageDailySales,
    int LeadTimeDays, int SafetyStock, int ReorderPoint, bool NeedsReorder);
