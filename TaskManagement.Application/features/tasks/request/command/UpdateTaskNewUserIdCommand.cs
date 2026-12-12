using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.features.tasks.request.command
{
    public class UpdateTaskNewUserIdCommand : IRequest<bool>
    {
        public int TaskId { get; set; }
        public int NewUserId { get; set; }
        
    }
}
