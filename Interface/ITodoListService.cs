using ToDoList.Api.ToDto;

namespace ToDoList.Api.Interface;

public interface ITodoListService
{
    Task<IEnumerable<TaskDto>> GetAllAsync();
    Task<TaskDto?> GetByIdAsync(int id);
    Task<TaskDto> CreateAsync(CreateTaskDto createTask);
    Task UpdateAsync(int id, UpdateTaskDto updateTask);
    Task DeleteAsync(int id);
}