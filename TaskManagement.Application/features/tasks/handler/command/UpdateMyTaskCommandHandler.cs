using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.tasks.request.command;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.features.tasks.handler.command
{
    public class UpdateMyTaskCommandHandler : IRequestHandler<UpdateMyTaskCommand, bool>
    {
        private readonly ITaskRepository _taskRepository;

        public UpdateMyTaskCommandHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<bool> Handle (UpdateMyTaskCommand request, CancellationToken cancellationToken)
        {

            var result = await _taskRepository.UpdateMyTaskAsync(new Tasks { Id = request.TaskId, status = request.TaskStatus },request.UserId, cancellationToken);

            if(result == true)
            
                return true;
            
            return false;

        }
    }
}
