using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.tasks.request.command;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.features.tasks.handler.command
{
    public class RestoreTaskCommandHandler : IRequestHandler<RestoreTaskComman,bool>
    {
        private readonly ITaskRepository _taskRepository;

        public RestoreTaskCommandHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }


        public async Task<bool> Handle (RestoreTaskComman request, CancellationToken cancellationToken)
        {
            var result = await _taskRepository.RestoreTaskAsync(request.TaskId, cancellationToken);

            return result;
        }

    }
}
