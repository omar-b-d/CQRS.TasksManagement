using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
namespace TaskManagement.Application.features.users.request.command
{
    public class SignUpCommand : IRequest<bool>
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
