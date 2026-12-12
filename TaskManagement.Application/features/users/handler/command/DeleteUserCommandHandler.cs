using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.users.request.command;
using TaskManagement.Application.Interfaces;
namespace TaskManagement.Application.features.users.handler.command
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var result = await _userRepository.DeleteUserAsync(request.UserId, cancellationToken);
            return result;
        }
    }
}
