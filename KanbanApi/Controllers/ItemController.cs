using KanbanApi.Models;
using KanbanApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace KanbanApi.Controllers;

[ApiController]
[Route("items")]
public class ItemController : ControllerBase
{
    private readonly ItemRepository _itemsRepository;

    public ItemController([FromServices] ItemRepository itemsRepository)
    {
        _itemsRepository = itemsRepository;
    }

    [HttpGet]
    public IActionResult GetItems([FromQuery] int columnId)
    {
        return Ok(_itemsRepository.GetItems(columnId));
    }

    [HttpGet("{id:int}")]
    public IActionResult GetItem([FromRoute] int id)
    {
        var item = _itemsRepository.GetItem(id);
        return item !=  null ? Ok(item) : NotFound();
    }

    [HttpPost]
    public IActionResult Add([FromBody] PostItem item)
    {
        int id = _itemsRepository.Add(item);
        return Ok(id);
    }

    [HttpPatch("toggle-done")]
    public IActionResult MarkDone([FromQuery] int itemId)
    {
        _itemsRepository.ToggleDone(itemId);
        return Ok();
    }

    [HttpPatch("{id:int}/change-description")]
    public IActionResult ChangeDescription([FromRoute] int id, [FromQuery] string newDescription)
    {
        _itemsRepository.ChangeDescription(id, newDescription);
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        _itemsRepository.Delete(id);
        return Ok();
    }
}