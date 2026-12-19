using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Opal.Application.Contracts;
using Opal.Application.Contracts.Repositories;
using Opal.Infrustructure.Data;
using Opal.Infrustructure.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Opal.Infrustructure.Extentions
{
    public static class DependencyInjections
    {
        public static void AddInfrustructureServices(this IServiceCollection services)

        {
            services.AddScoped<IApplicationUnitOfWork, ApplicationUnitOfWork>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        }
    }
}
