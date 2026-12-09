using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Interfaces
{
    public interface ITaskRepository
    {
       Task AddTaskAsync(Tasks task, CancellationToken cancellationToken);

        Task<Tasks?> GetTaskAsync(int id, CancellationToken cancellationToken);

        Task<List<Tasks>> GetAllTasksAsync(int pagenunber, int pagesize, CancellationToken cancellationToken);

        
    }

    
}
