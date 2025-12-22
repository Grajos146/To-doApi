using Microsoft.EntityFrameworkCore;
using ToDoList.Api.Data;
using ToDoList.Api.Entitites;
using ToDoList.Api.Interface;
using ToDoList.Api.Mapping;
using ToDoList.Api.ToDto;
using static ToDoList.Api.ToDto.CreateTaskDto;

namespace ToDoList.Api.Services;

public class TodoListService : ITodoListService
{
    private readonly ApplicationDbContext _db;

    public TodoListService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TaskDto> CreateAsync(CreateTaskDto createTask)
    {
        Todo task = createTask.ToEntity();
        var status = await _db.Status.FindAsync(createTask.StatusId);
        if (status is null)
        {
            throw new ArgumentException($"Status with ID {createTask.StatusId} not found.");
        }
        task.Status = status;

        _db.Todos.Add(task);
        await _db.SaveChangesAsync();
        return task.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
        await _db.Todos.Where(t => t.Id == id).ExecuteDeleteAsync();
    }

    public async Task<IEnumerable<TaskDto>> GetAllAsync()
    {
        return await _db
            .Todos.Include(t => t.Status).AsNoTracking()
            .Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title ?? string.Empty,
                Status = t.Status.Title ?? string.Empty,
                CreatedAt = t.CreatedAt
            }
            )
            .ToListAsync();
    }

    public async Task<TaskDto?> GetByIdAsync(int id)
    {
        var task = await _db
            .Todos.Include(t => t.Status)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);
        return task?.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateTaskDto updateTask)
    {
        var task = await _db.Todos.FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
        {
            throw new ArgumentException($"Task with ID {id} not found.");
        }

        var status = await _db.Status.FindAsync(updateTask.StatusId);
        if (status is null)
        {
            throw new ArgumentException($"Status with ID {updateTask.StatusId} not found.");
        }

        updateTask.UpdateEntity(task);
        task.Status = status;
        await _db.SaveChangesAsync();
    }
}
