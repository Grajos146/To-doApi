using ToDoList.Api.Data;
using ToDoList.Api.Entitites;
using ToDoList.Api.Mapping;
using ToDoList.Api.ToDto;
using ToDoList.Api.Validation;
using Microsoft.EntityFrameworkCore;



namespace ToDoList.Api.MyEndPoints;

public static class ToDoListEndPoints
{
    const string GetEndPointName = "GetTaskById";
    
    public static RouteGroupBuilder MapToDoListEndPointsAsync(this WebApplication app)
    {
        var group = app.MapGroup("tasks");

        //GET EndPoints
        group.MapGet("/", async (ToDoListContext db) => {
            return await db.Todos
                .Include(task => task.Status)
                .Select(task => task.ToDto())
                .AsNoTracking()
                .ToListAsync();
        });

        //GET by Id EndPoints
        group.MapGet("/{id}", async (int id, ToDoListContext db) => {
            var task = await db.Todos.FindAsync(id);
            return task is null ? Results.NotFound() : Results.Ok(task.ToDto());
        })
        .WithName(GetEndPointName);

        // POST
        group.MapPost("/", async (CreateTaskDto createTask, ToDoListContext db) =>
        {

            Todo task = createTask.ToEntity();
            task.Status = await db.Status.FindAsync(createTask.StatusId);

            if (task.Status is null)
            {
                return Results.NotFound($"Status with ID {createTask.StatusId} not found.");
            }

            db.Todos.Add(task);
            await db.SaveChangesAsync();

            return Results.CreatedAtRoute(GetEndPointName,
            new { id = task.Id },
            task.ToDto());
        })
        .AddEndpointFilter<ValidationFilter<CreateTaskDto>>();

        //PUT                                                                                                                                                                                                                                                                            
        group.MapPut("/{id}", async(int id, UpdateTaskDto updateTask, ToDoListContext db) =>
        {
            var task = await db.Todos.FindAsync(id); 
            if (task is null) return Results.NotFound();

            updateTask.UpdateEntity(task); 
            var status = await db.Status.FindAsync(updateTask.StatusId);
            if (status is null) return Results.NotFound($"Status with ID {updateTask.StatusId} not found.");
            task.Status = status;

            db.Todos.Update(task);
            await db.SaveChangesAsync();


            return Results.NoContent();
        })
        .AddEndpointFilter<ValidationFilter<UpdateTaskDto>>();

        //DELETE
        group.MapDelete("/{id}", async (int id, ToDoListContext db) => {
          await db.Todos
            .Where(task => task.Id == id)
            .ExecuteDeleteAsync();
            
            return Results.NoContent();
        });

        return group;

    }
}
