using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Interfaces
{
    public interface IRevokedTokenRepository
    {

        Task AddRevokedTokenAsync(RevokedToken revokedToken, CancellationToken cancellationToken);
        Task<bool> IsTokenRevokedAsync(string jti, CancellationToken cancellationToken);
    }
}
