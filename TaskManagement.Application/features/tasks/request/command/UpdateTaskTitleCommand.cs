using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
namespace TaskManagement.Application.features.tasks.request.command
{
    public class UpdateTaskTitleCommand : IRequest<bool>
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = "";
    
    }
}
