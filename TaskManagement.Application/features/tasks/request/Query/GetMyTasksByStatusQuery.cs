using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
namespace TaskManagement.Application.features.tasks.request.Query
{
    public class GetMyTasksByStatusQuery : IRequest<List<Tasks>>
    {
        public int UserId { get; set; }
        public StatusEnum Status { get; set; }
        public int PageNumber { get; set; }
    }
}
