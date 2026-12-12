using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query;
using TaskManagement.Application.features.tasks.request.command;
using TaskManagement.Application.features.tasks.request.Query;
using TaskManagement.Domain.DTOs;
using TaskManagement.Domain.Enums;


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
        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}/GetAllTasks")]

        public async Task<IActionResult> GetAllTasks([FromRoute] int id,CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetAllTasksQuery { PageNumber = id }, cancellationToken);

            if (id <= 0)
                return BadRequest("Page number must be greater than 0");

            return Ok(result);


        }

        [Authorize]
        [HttpGet("{id:int}/GetMyTasks")]

        public async Task<IActionResult> GetMyTasks([FromRoute] int id , CancellationToken cancellationToken)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value?? "0");
            if(userId == 0)
            {
                return Unauthorized("User not authorized");
            }

            var result = await _sender.Send(new GetMyTasksQuery { UserId = userId, PageNumber = id }, cancellationToken);

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/DeleteTask")]

        public async Task<IActionResult> DeleteTask([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new DeleteTaskCommand { TaskId = id }, cancellationToken);
            if(result == false)
            
                return NotFound($"Task with ID {id} not found");
            
            return Ok($"Task with ID {id} has been deleted successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/RestoreTask")]

        public async Task<IActionResult> RestorTask([FromRoute] int id,CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new RestoreTaskComman { TaskId = id}, cancellationToken);

            if(result == false)
            
                return NotFound($"Task with ID {id} not found");

            return Ok($"Task with ID {id} has been restored successfully");

        }
        [Authorize]
        [HttpPost("{id:int}/UpdateMyTaskStatus")]

        public async Task<IActionResult> UpdateMyTask([FromRoute] int id, [FromBody] StatusEnum status, CancellationToken cancellationToken)
        {
            var UserId = int.Parse(User.FindFirst("sub")?.Value ?? "0");

            if(UserId == 0)
                return Unauthorized("User not authorized");

            var result = await _sender.Send(new UpdateMyTaskCommand { TaskStatus = status, UserId = UserId, TaskId = id }, cancellationToken);

            if(result == false)

                return NotFound($"Task with ID {id} not found");

            return Ok($"Task with ID {id} has been updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/UpdateTaskNewUserId")]

        public async Task<IActionResult> UpdateTaskNewUserId([FromRoute] int id, [FromBody] UpdateTaskNewUserIdDTO newUserDTO, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new UpdateTaskNewUserIdCommand { TaskId = id , NewUserId = newUserDTO.NewUserId }, cancellationToken);

            if(result == false)
                return NotFound($"Task with ID {id} not found");

            return Ok($"Task user with ID {id} has been updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/UpdateTaskStatus")]

        public async Task<IActionResult> UpdateTaskStatus([FromRoute] int id, [FromBody] StatusEnum status, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new UpdateTaskStatusCommand { TaskId = id, TaskStatus = status }, cancellationToken);
            if (result == false)
                return NotFound($"Task with ID {id} not found");

            return Ok($"Task status with ID {id} has been updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/UpdateTaskTitle")]

        public async Task<IActionResult> UpdateTaskTitle([FromRoute] int id, [FromBody] UpdateTaskTitleDTO titleDTO, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new UpdateTaskTitleCommand { TaskId = id, Title = titleDTO.Title }, cancellationToken);
            if (result == false)
                return NotFound($"Task with ID {id} not found");

            return Ok($"Task title with ID {id} has been updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/UpdateTaskDescription")]
        public async Task<IActionResult> UpdateTaskDescription([FromRoute] int id, [FromBody] UpdateTaskDescriptionDTO descriptionDTO, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new UpdateTaskDescriptionCommand { TaskId = id, Description = descriptionDTO.Description }, cancellationToken);
            if (result == false)
                return NotFound($"Task with ID {id} not found");

            return Ok($"Task description with ID {id} has been updated successfully");
        }

        [Authorize]
        [HttpGet("{id:int}/GetMyTasksByStatus")]

        public async Task<IActionResult> GetMyTasksByStatus([FromRoute] int id, [FromQuery] StatusEnum status , CancellationToken cancellationToken)
        {
            var UserId = int.Parse(User.FindFirst("sub")?.Value ?? "0");
            if (UserId == 0)
                return Unauthorized("User not authorized");

            var result = await _sender.Send(new GetMyTasksByStatusQuery { UserId = UserId, PageNumber = id, Status = status }, cancellationToken);
            if(result == null)
                return NotFound($"No tasks found with status {status}");

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}/GetAllTasksByStatus")]
        public async Task<IActionResult> GetAllTasksByStatus([FromRoute] int id, [FromQuery] StatusEnum status , CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetAllTasksByStatusQuery { PagenNmber = id, status =  status }, cancellationToken);
           
            if(result == null)
                return NotFound($"No tasks found with status { status}");

            return Ok(result);
        }

    }

        


    
}
