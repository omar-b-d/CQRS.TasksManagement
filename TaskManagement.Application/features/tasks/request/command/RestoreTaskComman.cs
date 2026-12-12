using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace TaskManagement.Application.features.tasks.request.command
{
    public class RestoreTaskComman : IRequest<bool>
    {
        public int TaskId { get; set; }
    }
}
