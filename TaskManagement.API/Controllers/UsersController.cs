using Microsoft.AspNetCore.Mvc;
using MediatR;
using TaskManagement.Application.features.users.handler;
using TaskManagement.Application.features.users.request;
using TaskManagement.Application.features.users.request.command;
using TaskManagement.Application.features.users.request.query;
using Microsoft.AspNetCore.Authorization;


namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly ISender _sender;
        public UsersController(ISender sender)
        {
            _sender = sender;
        }
        [AllowAnonymous]
        [HttpPost("signup")]

        public async Task<IActionResult> SignUp([FromBody] SignUpCommand user,CancellationToken cancellationToken)
        {
            var result = await _sender.Send(user,cancellationToken);

            if (result == true)
                return Ok("User added successfully");

            return Conflict("Email is already exists");
        }

        [AllowAnonymous]
        [HttpPost("Login")]

        public async Task<IActionResult> Login([FromBody] LoginQuery request,CancellationToken cancellationToken)
        {
            var token = await _sender.Send(request,cancellationToken);

            if (token == null)
                return Unauthorized("Invalid email or password");

            return Ok(new { Token = token });
        }

    }
}
