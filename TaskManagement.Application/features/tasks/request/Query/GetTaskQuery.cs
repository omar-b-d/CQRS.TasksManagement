using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using MediatR;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.features.tasks.request.Query
{
    public class GetTaskQuery :IRequest<Tasks?>
    {
        public int Id { get; set; }

        
    }
}
