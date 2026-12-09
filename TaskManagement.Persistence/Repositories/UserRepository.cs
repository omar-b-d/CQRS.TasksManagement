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
            var user = await _dbContext.Users.FirstOrDefaultAsync(u=> u.Email ==email, cancellationToken);

            return user;
                
        }

        

    }
}
