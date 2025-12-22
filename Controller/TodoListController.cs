using Microsoft.AspNetCore.Mvc;
using ToDoList.Api.Interface;
using ToDoList.Api.Services;
using ToDoList.Api.ToDto;
using static ToDoList.Api.ToDto.CreateTaskDto;

namespace ToDoList.Api.Controllers;

[ApiController]
[Route("tasks")]
public class ToDoListController : ControllerBase
{
    private readonly ITodoListService _todoListService;

    public ToDoListController(ITodoListService todoListService)
    {
        _todoListService = todoListService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await _todoListService.GetAllAsync();
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _todoListService.GetByIdAsync(id);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskDto createTaskDto)
    {
        try
        {
            var createdTask = await _todoListService.CreateAsync(createTaskDto);
            return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTaskDto updateTaskDto)
    {
        try
        {
            await _todoListService.UpdateAsync(id, updateTaskDto);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _todoListService.DeleteAsync(id);
        return NoContent();
    }
}