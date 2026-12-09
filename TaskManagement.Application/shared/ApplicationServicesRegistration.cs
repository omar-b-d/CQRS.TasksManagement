using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagement.Application.shared
{
    public static class ApplicationServicesRegistration
    {
        public static void ConfigureApplicationService(IServiceCollection service)
        {
            service.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationServicesRegistration).Assembly));
        }
                
    }
}
