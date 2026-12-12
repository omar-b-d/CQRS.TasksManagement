using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;


namespace TaskManagement.Infrastructure.Services
{
    public class JwtTokenService : IJwtTokenService
    {

        private readonly IConfiguration _configuration;

        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GenerateToken(Users user)
        {


            List<Claim> claims = new List<Claim>
            {
                new Claim("sub",user.Id.ToString()),
                new Claim("role",user.Role.ToString()),
                new Claim("jti", Guid.NewGuid().ToString())
            };

            var Jwtkey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt Key is missing");
            byte[] keybyte = Convert.FromBase64String(Jwtkey);
            var securitykey = new SymmetricSecurityKey(keybyte);
            var credentials = new SigningCredentials(securitykey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(

                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials


                );

            var tokenHandler = new JwtSecurityTokenHandler();

            string tokenString = tokenHandler.WriteToken(token);

            return tokenString;

        }
    }
}
