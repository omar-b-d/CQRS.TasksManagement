using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.tasks.request.command;
using TaskManagement.Application.Interfaces;
namespace TaskManagement.Application.features.tasks.handler.command
{
    public class UpdateTaskNewUserIdCommandHandler : IRequestHandler<UpdateTaskNewUserIdCommand,bool>
    {
        private readonly ITaskRepository _taskRepository;
        public UpdateTaskNewUserIdCommandHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }
        public async Task<bool> Handle(UpdateTaskNewUserIdCommand request, CancellationToken cancellationToken)
        {
            var result = await _taskRepository.UpdateTaskNewUserIdAsync(request.TaskId, request.NewUserId, cancellationToken);
            return result;
        }
    }
}
