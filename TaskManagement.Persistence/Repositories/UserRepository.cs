using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Application.Interfaces;
using TaskManagement.Persistence.DatabaseAccess;

namespace TaskManagement.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly TaskManagementDbContext _dbContext;

        public UserRepository(TaskManagementDbContext dbContext )
        {
            _dbContext= dbContext;
        }

        public async Task AddUserAsync(Users User, CancellationToken cancellationToken)
        {
            var user = _dbContext.Users.Add(User);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

       public async Task<bool> EmailValidationAsync(string email,CancellationToken cancellationToken)
        {
            var result = await _dbContext.Users.FirstOrDefaultAsync(u=> u.Email == email,cancellationToken);

            if (result == null)
                return true;

            return false;

        }

        public async Task<Users?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u=> u.Email ==email && u.IsDeleted == false, cancellationToken);

            return user;
                
        }

        public async Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted == false);
            if (user != null)
            {
                user.IsDeleted = true;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }

        public async Task<bool> RestoreUserAsync(int id, CancellationToken cancellationToken)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted == true);
            if (user != null)
            {
                user.IsDeleted = false;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }

        public async Task<bool> IsUserActiveAsync(int userId,CancellationToken cancellationToken)
        {
            return await _dbContext.Users.AnyAsync(u => u.Id == userId && u.IsDeleted == false,cancellationToken);
        }






    }
}
