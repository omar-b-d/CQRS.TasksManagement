using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Persistence.DatabaseAccess;

namespace TaskManagement.Persistence.Repositories
{
    public class RevokedTokenRepository : IRevokedTokenRepository
    {

        private readonly TaskManagementDbContext _dbContext;

        public RevokedTokenRepository(TaskManagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddRevokedTokenAsync(RevokedToken revokedToken, CancellationToken cancellationToken)
        {
            await _dbContext.RevokedTokens.AddAsync(revokedToken, cancellationToken);

            await _dbContext.SaveChangesAsync(cancellationToken);

        }

        public async Task<bool> IsTokenRevokedAsync(string jti, CancellationToken cancellationToken)
        {
            return await _dbContext.RevokedTokens.AnyAsync(rt => rt.Jti == jti, cancellationToken);
        }
    }
}
