
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.shared;
using TaskManagement.Persistence.Repositories;
using TaskManagement.Persistence.shared;
using TaskManagement.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;


namespace TaskManagement.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Components ??= new OpenApiComponents();

                    document.Components.SecuritySchemes ??=
                        new Dictionary<string, IOpenApiSecurityScheme>();

                    document.Components.SecuritySchemes["Bearer"] =
                        new OpenApiSecurityScheme
                        {
                            Type = SecuritySchemeType.Http,
                            Scheme = "bearer",
                            BearerFormat = "JWT",
                            Description = "Enter your JWT token"
                        };

                    foreach (var path in document.Paths.Values)
                    {
                        foreach (var operation in path.Operations.Values)
                        {
                            operation.Security ??= [];

                            operation.Security.Add(new OpenApiSecurityRequirement
                            {
                                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                            });
                        }
                    }

                    return Task.CompletedTask;
                });
            });


            ApplicationServicesRegistration.ConfigureApplicationService(builder.Services);
            PersistenceServicesRegistration.ConfigureDatabaseAccess(builder.Services,builder.Configuration);
            builder.Services.AddScoped<IRevokedTokenRepository, RevokedTokenRepository>();
            builder.Services.AddScoped<ITaskRepository, TaskRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            var jwtkey = builder.Configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Jwt Key is missing");


            byte[] keybytes = Convert.FromBase64String(jwtkey);

            var securityKey = new SymmetricSecurityKey(keybytes);

            

            builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

            builder.Services
     .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
     .AddJwtBearer(options =>
     {
         options.MapInboundClaims = false;

         options.TokenValidationParameters = new TokenValidationParameters
         {
             ValidateIssuer = true,
             ValidIssuer = builder.Configuration["Jwt:Issuer"],

             ValidateAudience = true,
             ValidAudience = builder.Configuration["Jwt:Audience"],

             ValidateIssuerSigningKey = true,
             IssuerSigningKey = securityKey,

             ValidateLifetime = true,
             ClockSkew = TimeSpan.Zero,

             RoleClaimType = "role",
             NameClaimType = "sub"
         };

         options.Events = new JwtBearerEvents
         {
             OnTokenValidated = async context =>
             {
                 string? jti = context.Principal?
                     .FindFirst("jti")?.Value;

                 if (string.IsNullOrEmpty(jti))
                 {
                     context.Fail("Token ID is missing");
                     return;
                 }

                 var repository = context.HttpContext
                     .RequestServices
                     .GetRequiredService<IRevokedTokenRepository>();

                 bool isRevoked = await repository.IsTokenRevokedAsync(
                     jti,
                     context.HttpContext.RequestAborted);

                 if (isRevoked)
                 {
                     context.Fail("Token has been revoked");
                 }

                 string? userIdValue = context.Principal?
    .FindFirst("sub")?.Value;

                 if (!int.TryParse(userIdValue, out int userId))
                 {
                     context.Fail("Invalid user ID");
                     return;
                 }

                 var userRepository = context.HttpContext.RequestServices
                     .GetRequiredService<IUserRepository>();

                 bool isActive = await userRepository.IsUserActiveAsync(
                     userId,
                     context.HttpContext.RequestAborted);

                 if (!isActive)
                 {
                     context.Fail("User account is deleted or inactive");
                     return;
                 }
             }



         };



     });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "v1");
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
