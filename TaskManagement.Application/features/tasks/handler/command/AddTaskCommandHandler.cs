using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.tasks.request.command;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.features.tasks.handler.command
{
    public class AddTaskCommandHandler :IRequestHandler<AddTaskCommand,string>
    {
        private readonly ITaskRepository _taskRepository;
       public AddTaskCommandHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<string> Handle(AddTaskCommand request , CancellationToken cancellationToken)
        {
             Tasks task = new Tasks { 
            
                Title = request.Title,
                Description = request.Description,
                AssignedToUserId = request.AssignedToUserID
            
            };

            await _taskRepository.AddTaskAsync(task,cancellationToken);

            return "Task Added successfully";

        }

    }
}
