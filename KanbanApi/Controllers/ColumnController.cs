using KanbanApi.Models;
using KanbanApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace KanbanApi.Controllers;

[ApiController]
[Route("columns")]
public class ColumnController :  ControllerBase
{
    private readonly ColumnRepository _columnsRepository;

    public ColumnController([FromServices] ColumnRepository columnsRepo)
    {
        _columnsRepository = columnsRepo;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_columnsRepository.GetAll());
    }

    [HttpPost]
    public IActionResult Add([FromBody] PostColumn column)
    {
        column.UserId ??= 1;

        int id = _columnsRepository.Add(column);

        return Ok(id);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        _columnsRepository.Delete(id);
        return Ok();
    }
}