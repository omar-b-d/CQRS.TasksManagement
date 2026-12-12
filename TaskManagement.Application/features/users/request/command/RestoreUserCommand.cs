using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
namespace TaskManagement.Application.features.users.request.command
{
    public class RestoreUserCommand : IRequest<bool>
    {
        public int UserId { get; set; }
    
    }
}
