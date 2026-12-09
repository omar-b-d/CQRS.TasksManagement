using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace TaskManagement.Application.features.tasks.request.command
{
    public class AddTaskCommand :IRequest<string>
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int AssignedToUserID { get; set; } 
    }
}
