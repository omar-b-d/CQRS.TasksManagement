using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.tasks.request.Query;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
namespace TaskManagement.Application.features.tasks.handler.Query
{
    public class GetMyTasksByStatusQueryHandler : IRequestHandler<GetMyTasksByStatusQuery, List<Tasks>>
    {
        private readonly ITaskRepository _taskRepository;

        public GetMyTasksByStatusQueryHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<List<Tasks>> Handle(GetMyTasksByStatusQuery request, CancellationToken cancellationToken)
        {
            
            var result = await _taskRepository.GetMyTasksByStatusAsync(request.UserId, request.Status, request.PageNumber, cancellationToken);
            return result;
        }

    }
}
