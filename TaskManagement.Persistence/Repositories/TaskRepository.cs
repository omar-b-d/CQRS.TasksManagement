using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Persistence.DatabaseAccess;

namespace TaskManagement.Persistence.Repositories
{
    public class TaskRepository :ITaskRepository
    {
        private readonly TaskManagementDbContext _dbContext;

        public TaskRepository(TaskManagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }
            
        public async Task AddTaskAsync(Tasks task,CancellationToken cancellationToken)
        {
            _dbContext.Tasks.Add(task);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

       public async Task<Tasks?> GetTaskAsync(int id, CancellationToken cancellationToken)
        {
            var task = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.IsDeleted == false,cancellationToken);

            

            return task;
                
            
        }

        public async Task<List<Tasks>> GetAllTasksAsync(int pagenumber , int pagesize, CancellationToken cancellationToken)
        {
            var tasks = await _dbContext.Tasks.Where(t => t.IsDeleted == false).OrderBy(t => t.Id).Skip((pagenumber - 1) * pagesize).Take(pagesize).ToListAsync(cancellationToken);

            return tasks;

        }

        

    }
}
