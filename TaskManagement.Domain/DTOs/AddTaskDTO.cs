using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagement.Domain.DTOs
{
    public class AddTaskDTO
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int AssignedToUserId { get; set; }
    }
}
