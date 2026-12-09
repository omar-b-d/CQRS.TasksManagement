using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Entities
{
    public class Tasks
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public String Title { get; set; } = "";
        [MaxLength(500)]
        public String Description { get; set; } = "";
        public int AssignedToUserId { get; set; }
        public bool IsDeleted { get; set; } = false;

        public StatusEnum status { get; set; } = StatusEnum.justAdded;
    }
}
