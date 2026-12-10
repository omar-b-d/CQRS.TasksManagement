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
    public class LoginQueryHandler : IRequestHandler<LoginQuery,string?>
    {

        private readonly IUserRepository _userRepository;

        private readonly IJwtTokenService _jwtTokenService;

        public LoginQueryHandler(IUserRepository userRepository, IJwtTokenService jwtTokenService)
        {
            _userRepository = userRepository;
            _jwtTokenService = jwtTokenService;
        }
        public async Task<string?> Handle (LoginQuery request,CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email,cancellationToken);

            if (user == null)
                return null;

            var Hasher = new PasswordHasher<Users>();

           var result = Hasher.VerifyHashedPassword(user, user.passwordHash, request.Password);

            if(result == PasswordVerificationResult.Failed)
                return null;

            string token = _jwtTokenService.GenerateToken(user);

            return token;


            
        }
    }
}
