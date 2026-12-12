using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Persistence.shared;
namespace TaskManagement.Persistence.DatabaseAccess
{
    public class TaskManagementDbContext :DbContext 
    {
        public TaskManagementDbContext(DbContextOptions<TaskManagementDbContext> options): base(options)
        {

        }

        public DbSet<Tasks> Tasks => Set<Tasks>();
        public DbSet<Users> Users => Set<Users>();
        public DbSet<RevokedToken> RevokedTokens { get; set; }



    }
}

