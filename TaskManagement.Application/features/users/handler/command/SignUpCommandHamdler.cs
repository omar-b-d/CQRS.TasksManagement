using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TaskManagement.Application.features.users.request.command;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;
namespace TaskManagement.Application.features.users.handler.command
{
    public class SignUpCommandHamdler :IRequestHandler<SignUpCommand,bool>
    {
        private readonly IUserRepository _userRepository;

        public SignUpCommandHamdler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(SignUpCommand request, CancellationToken cancellationToken)
        {
            var result = await _userRepository.EmailValidationAsync (request.Email,cancellationToken);

            if (result == true)
            {
                Users user = new Users
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email

                };

                var Hash = new PasswordHasher<Users>();

                user.passwordHash = Hash.HashPassword(user, request.Password);

                await _userRepository.AddUserAsync(user, cancellationToken);

                return true;

            }

            return false;
        


        }
    }
}
