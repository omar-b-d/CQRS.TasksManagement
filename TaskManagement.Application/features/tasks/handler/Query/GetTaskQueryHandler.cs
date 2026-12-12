using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Application.features.tasks.request.Query;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.features.tasks.handler.Query
{

    internal class GetTaskQueryHandler :IRequestHandler<GetTaskQuery,Tasks?>
    {
        private readonly ITaskRepository _taskRepository;
        public GetTaskQueryHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<Tasks?> Handle(GetTaskQuery request,CancellationToken cancellationToken)
        {
            var result = await _taskRepository.GetTaskAsync(request.Id, cancellationToken);

            

            return result;
        }
    }
}
