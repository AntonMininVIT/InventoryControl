using InventoryControl.Domain.Model;
using InventoryControl.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;

namespace InventoryControl.API.Controllers;

[ApiController]
[Route("api/orders")]
public class PurchaseOrderController : ControllerBase
{
    private readonly PurchaseOrderRepository _repository;

    public PurchaseOrderController(PurchaseOrderRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Read: получить все записи.</summary>
    [HttpGet]
    public async Task<ActionResult<List<PurchaseOrder>>> GetAll()
        => Ok(await _repository.GetAllAsync());

    /// <summary>Read: получить запись по Id.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PurchaseOrder>> GetById(Guid id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    /// <summary>Create: добавить запись.</summary>
    [HttpPost]
    public async Task<ActionResult<PurchaseOrder>> Create(PurchaseOrder item)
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
    public async Task<IActionResult> Update(Guid id, PurchaseOrder item)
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
}
