using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.features.tasks.request.command;
namespace TaskManagement.Application.features.tasks.handler.command
{
    internal class UpdateTaskDescriptionCommandHandler : IRequestHandler<UpdateTaskDescriptionCommand, bool>
    {
        private readonly ITaskRepository _taskRepository;
        public UpdateTaskDescriptionCommandHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }
        public async Task<bool> Handle(UpdateTaskDescriptionCommand request, CancellationToken cancellationToken)
        {
            var result = await _taskRepository.UpdateTaskDescriptionAsync(request.TaskId, request.Description, cancellationToken);
            return result;
        }
    }
}
