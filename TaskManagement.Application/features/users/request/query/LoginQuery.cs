using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace TaskManagement.Application.features.users.request.query
{
    public class LoginQuery :IRequest<string?>
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
