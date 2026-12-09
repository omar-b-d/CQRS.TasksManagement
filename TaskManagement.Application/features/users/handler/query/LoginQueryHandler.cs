using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Application.features.users.request.query;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
namespace TaskManagement.Application.features.users.handler.query
{
    public class LoginQueryHandler : IRequestHandler<LoginQuery,bool>
    {

        private readonly IUserRepository _userRepository;

        public LoginQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<bool> Handle (LoginQuery request,CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email,cancellationToken);

            if (user == null)
                return false;

            var Hasher = new PasswordHasher<Users>();

           var result = Hasher.VerifyHashedPassword(user, user.passwordHash, request.Password);

            if(result == PasswordVerificationResult.Failed)
                return false;

            return true;


            
        }
    }
}
