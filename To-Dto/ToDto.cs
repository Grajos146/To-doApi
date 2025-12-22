namespace ToDoList.Api.ToDto;

public record class TaskDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
};

public record class CreateTaskDto
{
    public string? Title { get; set; }
    public int StatusId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public record class UpdateTaskDto
{
    public string? Title { get; set; }
    public int StatusId { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public record class StatusDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
