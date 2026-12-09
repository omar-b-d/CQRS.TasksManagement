using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.features.tasks.request.Query
{
    public class GetAllTasksQuery : IRequest<List<Tasks>> 
    {
        public int PageNumber { get; set; }
    }
}
