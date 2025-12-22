using Microsoft.EntityFrameworkCore;
using ToDoList.Api.Data;
using ToDoList.Api.Interface;
using ToDoList.Api.Mapping;
using ToDoList.Api.ToDto;

namespace ToDoList.Api.Services;

public class StatusServices : IStatusService
{
    private readonly ApplicationDbContext _db;

    public StatusServices(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<StatusDto>> GetStatusAsync()
    {
        var status = await _db
            .Status.Select(status => status.ToStatusDto())
            .AsNoTracking()
            .ToListAsync();

        return status;
    }
}
