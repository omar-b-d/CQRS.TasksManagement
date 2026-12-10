using Microsoft.AspNetCore.Mvc;
using MediatR;
using TaskManagement.Application.features.tasks.request.command;
using TaskManagement.Application.features.tasks.request.Query;
using Microsoft.AspNetCore.Authorization;


namespace TaskManagement.API.Controllers
{

    [ApiController]
    [Route("api/tasks")]
    public class TaskController : ControllerBase 
    {
        private readonly ISender _sender;

        public TaskController(ISender sender)
        {
            _sender = sender;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("AddTask")]

        public async Task<IActionResult> AddTask([FromBody] AddTaskCommand command,CancellationToken cancellationToken)
        {
            var result = await _sender.Send(command,cancellationToken);

            return Ok(result);
            
        }
        [Authorize]
        [HttpGet("{id:int}/GetTask")]

        public async Task<IActionResult> GetTask ([FromRoute]int id,CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetTaskQuery { Id = id }, cancellationToken);

            if (result == null) 
                return NotFound("Task Not found");

            return Ok(result);
        }
        [Authorize]
        [HttpGet("{id:int}/GetAllTasks")]

        public async Task<IActionResult> GetAllTasks([FromRoute] int id,CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetAllTasksQuery { PageNumber = id }, cancellationToken);

            if (id <= 0)
                return BadRequest("Page number must be greater than 0");

            return Ok(result);


        }

    }
}
