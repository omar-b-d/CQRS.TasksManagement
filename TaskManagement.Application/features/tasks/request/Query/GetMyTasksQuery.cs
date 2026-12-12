using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.features.tasks.request.Query
{
    public class GetMyTasksQuery :  IRequest<List<Tasks>>
    {
        public int UserId { get; set; }
        public int PageNumber { get; set; }
    }
}
