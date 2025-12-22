using ToDoList.Api.Entitites;
using ToDoList.Api.ToDto;

namespace ToDoList.Api.Mapping;

public static class TodoMapping
{
    public static Todo ToEntity(this CreateTaskDto createTask) =>
        new Todo
        {
            Title = createTask.Title,
            StatusId = createTask.StatusId,
            CreatedAt = createTask.CreatedAt,
        };

    public static TaskDto ToDto(this Todo task)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title ?? string.Empty,
            Status = task.Status.Title ?? string.Empty,
            CreatedAt = task.CreatedAt,
        };
    }

    public static Todo UpdateEntity(this UpdateTaskDto updateTask, Todo task)
    {
        task.Title = updateTask.Title;
        task.StatusId = updateTask.StatusId;
        task.UpdatedAt = updateTask.UpdatedAt;

        return task;
    }

    public static StatusDto ToStatusDto(this Status status)
    {
        return new StatusDto { Id = status.Id, Name = status.Title ?? string.Empty };
    }
}
