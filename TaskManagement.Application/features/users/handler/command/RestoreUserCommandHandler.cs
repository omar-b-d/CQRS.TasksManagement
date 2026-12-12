using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.users.request.command;
using TaskManagement.Application.Interfaces;
namespace TaskManagement.Application.features.users.handler.command
{
    internal class RestoreUserCommandHandler : IRequestHandler<RestoreUserCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        public RestoreUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<bool> Handle(RestoreUserCommand request, CancellationToken cancellationToken)
        {
            var result = await _userRepository.RestoreUserAsync(request.UserId, cancellationToken);
            return result;
        }
    
    }
}
