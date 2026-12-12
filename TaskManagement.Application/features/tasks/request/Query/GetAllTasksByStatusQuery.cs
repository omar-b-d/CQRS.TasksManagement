using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
namespace TaskManagement.Application.features.tasks.request.Query
{
    public class GetAllTasksByStatusQuery : IRequest<List<Tasks>>
    {
        public StatusEnum status { get; set; }

        public int PagenNmber { get; set; }
    }
}
