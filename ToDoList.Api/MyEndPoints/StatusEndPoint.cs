using ToDoList.Api.Data;
using ToDoList.Api.ToDto;
using Microsoft.EntityFrameworkCore;
using ToDoList.Api.Mapping;

namespace ToDoList.Api.MyEndPoints;

public static class StatusEndPoint
{
    public static RouteGroupBuilder MapStatusEndPointAsync(this WebApplication app)
    {
        var group = app.MapGroup("status");

        //GET EndPoints
        group.MapGet("/", async (ToDoListContext db) => {
            return await db.Status
                .Select(status => status.ToDto())
                .AsNoTracking()
                .ToListAsync();
        });

        return group;
    }
}
