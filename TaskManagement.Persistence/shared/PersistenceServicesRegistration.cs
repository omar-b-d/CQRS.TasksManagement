using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Persistence.DatabaseAccess;

namespace TaskManagement.Persistence.shared
{
    public static class PersistenceServicesRegistration
    {
        public static void ConfigureDatabaseAccess(IServiceCollection service,IConfiguration configuration)
        {

            service.AddDbContext<TaskManagementDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        }

    }
}
