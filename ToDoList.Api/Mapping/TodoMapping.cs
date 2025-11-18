using ToDoList.Api.Entitites;
using ToDoList.Api.ToDto;

namespace ToDoList.Api.Mapping;

public static class TodoMapping
{
    public static Todo ToEntity(this CreateTaskDto createTask)
    {
        return new Todo
        {
            Title = createTask.Title,
            StatusId = createTask.StatusId,
            CreatedAt = createTask.CreatedAt
        };
    }

    public static TaskDto ToDto(this Todo task)
    {
        return new TaskDto(
            task.Id,
            task.Title ?? string.Empty,
            task.Status?.Title ?? string.Empty,
            task.CreatedAt
        );
    }

    public static Todo UpdateEntity(this UpdateTaskDto updateTask, Todo task)
    {
        task.Title = updateTask.Title;
        task.StatusId = updateTask.StatusId!;
        task.CreatedAt = updateTask.CreatedAt;

        return task;
    }

    public static StatusDto ToDto(this Status status)
    {
        return new StatusDto(
            status.Id,
            status.Title ?? string.Empty
        );
    }
}
