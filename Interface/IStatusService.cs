using ToDoList.Api.ToDto;

namespace ToDoList.Api.Interface;

public interface IStatusService
{
    Task<IEnumerable<StatusDto>> GetStatusAsync();
}
