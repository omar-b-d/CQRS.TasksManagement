using Azure.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Persistence.DatabaseAccess;

namespace TaskManagement.Persistence.Repositories
{
    public class TaskRepository :ITaskRepository
    {
        private readonly TaskManagementDbContext _dbContext;
        
        private readonly IUserRepository _userRepository;

        public TaskRepository(TaskManagementDbContext dbContext, IUserRepository userRepository)
        {
            _dbContext = dbContext;
            _userRepository = userRepository;
        }
            
        public async Task<bool> AddTaskAsync(Tasks task,int UserId, CancellationToken cancellationToken)
        {
            bool isActive = await _userRepository.IsUserActiveAsync(UserId, cancellationToken);

            if (isActive == false)
                return false;

            _dbContext.Tasks.Add(task);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }

       

        public async Task<List<Tasks>> GetAllTasksAsync(int pagenumber , int pagesize, CancellationToken cancellationToken)
        {
            
            var tasks = await _dbContext.Tasks.Where(t => t.IsDeleted == false).OrderBy(t => t.Id).Skip((pagenumber - 1) * pagesize).Take(pagesize).ToListAsync(cancellationToken);

            return tasks;

        }

        public async Task<List<Tasks>> GetAllTasksByUserIdAsync(int userId, int pagenumber, int pagesize, CancellationToken cancellationToken)
        {
            var tasks = await _dbContext.Tasks.Where(t => t.AssignedToUserId == userId && t.IsDeleted == false).OrderBy(t => t.Id).Skip((pagenumber - 1) * pagesize).Take(pagesize).ToListAsync(cancellationToken);
            return tasks;
        }

        public async Task<bool> DeleteTaskAsync(int id , CancellationToken cancellationToken)
        {
            var task = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.IsDeleted == false);

            if (task != null)
            {
                task.IsDeleted = true;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }

            return false;
        }

        public async Task<bool> RestoreTaskAsync(int id, CancellationToken cancellationToken)
        {
            var task = await _dbContext.Tasks.FirstOrDefaultAsync(t=> t.Id == id && t.IsDeleted == true);

            if(task != null)
            {
                task.IsDeleted = false;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }

            return false;
        }

        public async Task<bool> UpdateMyTaskAsync(Tasks task, int userId, CancellationToken cancellationToken)
        {
            var taskToUpdate = await _dbContext.Tasks.FirstOrDefaultAsync(t=> t.Id == task.Id && t.IsDeleted == false && t.AssignedToUserId == userId);
            if(taskToUpdate != null)
            {
                taskToUpdate.status = task.status;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;

           
        }

        public async Task<bool> UpdateTaskNewUserIdAsync(int taskId, int newUserId, CancellationToken cancellationToken)
        {
            bool isActive = await _userRepository.IsUserActiveAsync(newUserId,cancellationToken);

            if (isActive == false)
                return false;

            var taskToUpdate = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.IsDeleted == false);
            if (taskToUpdate != null)
            {
                taskToUpdate.AssignedToUserId = newUserId;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }
        
        public async Task<bool> UpdateTaskStatusAsync(int taskId, StatusEnum status ,CancellationToken cancellationToken)
        {
            var taskToUpdate = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.IsDeleted == false);
            if (taskToUpdate != null)
            {
                taskToUpdate.status = status;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }

        public async Task<bool> UpdateTaskTitleAsync(int taskId, string title, CancellationToken cancellationToken)
        {
            var taskToUpdate = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.IsDeleted == false);
            if (taskToUpdate != null)
            {
                taskToUpdate.Title = title;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }

        public async Task<bool> UpdateTaskDescriptionAsync(int taskId, string description, CancellationToken cancellationToken)
        {
            var taskToUpdate = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.IsDeleted == false);
            if (taskToUpdate != null)
            {
                taskToUpdate.Description = description;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }

        public async Task<List<Tasks>> GetMyTasksByStatusAsync(int userId, StatusEnum status, int pagenumber, CancellationToken cancellationToken)
        {
            const int pagesize = 5;
            var tasks = await _dbContext.Tasks.Where(t => t.AssignedToUserId == userId && t.status == status && t.IsDeleted == false).OrderBy(t => t.Id).Skip((pagenumber - 1) * pagesize).Take(pagesize).ToListAsync(cancellationToken);
            return tasks;
        }

        public async Task<List<Tasks>> GetAllTasksByStatusAsync(StatusEnum status, int pagenumber, CancellationToken cancellationToken)
        {
           
            const int pagesize = 5;

            var tasks = await _dbContext.Tasks.Where(t => t.status == status && t.IsDeleted == false).OrderBy(t => t.Id).Skip((pagenumber - 1) * pagesize).Take(pagesize).ToListAsync(cancellationToken);
            
            return tasks;
        }
    }
}
