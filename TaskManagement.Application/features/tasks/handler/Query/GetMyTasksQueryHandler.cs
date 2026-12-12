using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.tasks.request.Query;
using TaskManagement.Domain.Entities;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.features.tasks.handler.Query
{
    public class GetMyTasksQueryHandler : IRequestHandler<GetMyTasksQuery,List<Tasks>>
    {
        private readonly ITaskRepository _taskRepository;

        public GetMyTasksQueryHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<List<Tasks>> Handle (GetMyTasksQuery request ,CancellationToken cancellationToken)
        {
            const int pagesize = 5;
            var result = await _taskRepository.GetAllTasksByUserIdAsync(request.UserId,request.PageNumber  ,pagesize, cancellationToken);
            return result;
        }
    }
}
