using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.tasks.request.command;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.features.tasks.handler.command
{
    internal class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, bool>
    {
        private readonly ITaskRepository _taskRepository;

        public DeleteTaskCommandHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<bool> Handle (DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            var result = await _taskRepository.DeleteTaskAsync(request.TaskId, cancellationToken);

            return result;
        }
    }
}
