using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.users.request.command;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
namespace TaskManagement.Application.features.users.handler.command
{
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Unit>
    {
        private readonly IRevokedTokenRepository _revokedTokenRepository;
        public LogoutCommandHandler(IRevokedTokenRepository revokedTokenRepository)
        {
            _revokedTokenRepository = revokedTokenRepository;
        }
        public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            var revokedToken = new RevokedToken
            {
                Jti = request.Jti,
                ExpirseAtUtc = request.ExpireAtUtc
            };
            await _revokedTokenRepository.AddRevokedTokenAsync(revokedToken, cancellationToken);
            return Unit.Value;
        }
    
    }
}
