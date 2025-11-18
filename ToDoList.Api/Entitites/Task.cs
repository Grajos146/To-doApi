using System;

namespace ToDoList.Api.Entitites;

public class Todo
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public int StatusId { get; set; }

    public Status? Status { get; set; }
    
    public DateTime CreatedAt { get; set; }
}
