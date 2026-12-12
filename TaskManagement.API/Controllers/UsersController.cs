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

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/DeleteUser")]

        public async Task<IActionResult> DeleteUser([FromRoute] int id, CancellationToken cancellationToken)
        {
           var userIdValue = User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdValue, out int currentUserId))
                return Unauthorized("User not authorized");
           

            if(currentUserId == id)
                return BadRequest("You cannot delete your own account");

            var result = await _sender.Send(new DeleteUserCommand { UserId = id }, cancellationToken);
            if (result == false)
                return NotFound($"User with ID {id} not found");

            return Ok($"User with ID {id} deleted successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/RestoreUser")]

        public async Task<IActionResult> RestoreUser([FromRoute] int id, CancellationToken cancellationToken)
        {
            var userIdValue = User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdValue, out int currentUserId))
                return Unauthorized("User not authorized");

            if (currentUserId == id)
                return BadRequest("You cannot restore your own account");

            var result = await _sender.Send(new RestoreUserCommand { UserId = id }, cancellationToken);
            if (result == false)
                return NotFound($"User with ID {id} not found");

            return Ok($"User with ID {id} restored successfully");
        }

        [Authorize]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout( CancellationToken cancellationToken)
        {
            var Jti = User.FindFirst("jti")?.Value?? string.Empty;
            var exp = User.FindFirst("exp")?.Value ?? string.Empty;
            var expL = long.TryParse(exp, out long expiration);

            if (string.IsNullOrEmpty(Jti) || string.IsNullOrEmpty(exp) || !expL)
                return Unauthorized("User not authorized");

            await _sender.Send(new LogoutCommand { Jti = Jti, ExpireAtUtc = DateTimeOffset.FromUnixTimeSeconds(expiration).UtcDateTime }, cancellationToken);

            return Ok("User logged out successfully");
        }
    }
}
