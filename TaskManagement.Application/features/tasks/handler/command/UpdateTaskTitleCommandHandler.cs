using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.tasks.request.command;
using TaskManagement.Application.Interfaces;
namespace TaskManagement.Application.features.tasks.handler.command
{
    public class UpdateTaskTitleCommandHandler :IRequestHandler<UpdateTaskTitleCommand, bool>
    {
        private readonly ITaskRepository _taskRepository;

        public UpdateTaskTitleCommandHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<bool> Handle(UpdateTaskTitleCommand request, CancellationToken cancellationToken)
        {
            var result = await _taskRepository.UpdateTaskTitleAsync(request.TaskId, request.Title, cancellationToken);
            return result;
        }
    }
}
