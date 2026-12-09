using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.tasks.request.Query;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.features.tasks.handler.Query
{
     class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery,List<Tasks>>
    {
        private readonly ITaskRepository _taskRepository;

        public GetAllTasksQueryHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<List<Tasks>> Handle(GetAllTasksQuery request,CancellationToken cancellationToken)
        {
            const int PageSize = 5;

            var result = await _taskRepository.GetAllTasksAsync(request.PageNumber, PageSize, cancellationToken);

            if (request.PageNumber <= 0)

                throw new ArgumentOutOfRangeException(nameof(request.PageNumber), "Page number must be greater than zero");
                                       

            return result;
        }

    }
}
