using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Application.features.tasks.request.command;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Interfaces
{
    public interface ITaskRepository
    {
       Task<bool> AddTaskAsync(Tasks task,int UserId, CancellationToken cancellationToken);

        
        Task<List<Tasks>> GetAllTasksAsync(int pagenunber, int pagesize, CancellationToken cancellationToken);

        Task<List<Tasks>> GetAllTasksByUserIdAsync(int userId, int pagenumber, int pagesize, CancellationToken cancellationToken);

        Task<bool> DeleteTaskAsync(int id, CancellationToken cancellationToken);

        Task<bool> RestoreTaskAsync(int id, CancellationToken cancellationToken);

        Task<bool> UpdateMyTaskAsync(Tasks task, int userId, CancellationToken cancellationToken);

        
        Task<bool> UpdateTaskNewUserIdAsync(int taskId, int newUserId, CancellationToken cancellationToken);

        Task<bool> UpdateTaskStatusAsync(int taskId, StatusEnum status ,CancellationToken cancellationToken);

        Task<bool> UpdateTaskTitleAsync(int taskId, string title, CancellationToken cancellationToken);

        Task<bool> UpdateTaskDescriptionAsync(int taskId, string description, CancellationToken cancellationToken);

        Task<List<Tasks>> GetMyTasksByStatusAsync(int userId, StatusEnum status, int pagenumber, CancellationToken cancellationToken);

        Task<List<Tasks>> GetAllTasksByStatusAsync(StatusEnum status, int pagenumber, CancellationToken cancellationToken);


    }

    
}
