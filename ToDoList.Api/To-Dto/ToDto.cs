namespace ToDoList.Api.ToDto;

public record class TaskDto(
    int Id,
    string Title,
    string Status ,
    DateTime CreatedAt
);

public record class CreateTaskDto(
    string Title,
    int StatusId,
    DateTime CreatedAt
);

public record class UpdateTaskDto(
    string Title,
    int StatusId,
    DateTime CreatedAt
);

public record class StatusDto(
    int Id,
    string Name
);


