using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Interfaces
{
    public interface  IUserRepository
    {
        Task AddUserAsync(Users user, CancellationToken cancellationToken);

        Task<bool> EmailValidationAsync (string Email,CancellationToken cancellationToken);

        Task<Users?> GetByEmailAsync (string Email,CancellationToken cancellationToken);

        Task<bool> DeleteUserAsync (int id, CancellationToken cancellationToken);

        Task<bool> RestoreUserAsync(int id, CancellationToken cancellationToken);

        Task<bool> IsUserActiveAsync(int userId,CancellationToken cancellationToken);  


    }
}
