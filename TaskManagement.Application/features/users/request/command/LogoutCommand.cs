using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
namespace TaskManagement.Application.features.users.request.command
{
    public class LogoutCommand : IRequest<Unit>
    {
        public string Jti { get; set; } = string.Empty;
        public DateTime ExpireAtUtc { get; set; }
    }
}
