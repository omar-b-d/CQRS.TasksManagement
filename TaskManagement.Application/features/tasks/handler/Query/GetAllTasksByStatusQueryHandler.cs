using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.tasks.request.Query;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
namespace TaskManagement.Application.features.tasks.handler.Query
{
    public class GetAllTasksByStatusQueryHandler : IRequestHandler<GetAllTasksByStatusQuery, List<Tasks>>
    {
        private readonly ITaskRepository _taskRepository;

        public GetAllTasksByStatusQueryHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<List<Tasks>> Handle(GetAllTasksByStatusQuery request, CancellationToken cancellationToken)
        {
            var result = await _taskRepository.GetAllTasksByStatusAsync(request.status, request.PagenNmber, cancellationToken);
            return result;
        }
    }
}
