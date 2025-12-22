using Microsoft.AspNetCore.Mvc;
using ToDoList.Api.Interface;
using ToDoList.Api.Services;

namespace ToDoList.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusController : ControllerBase
    {
        private readonly IStatusService _statusServices;

        public StatusController(IStatusService statusServices)
        {
            _statusServices = statusServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetStatus()
        {
            var status = await _statusServices.GetStatusAsync();

            return Ok();        }
    }
}
