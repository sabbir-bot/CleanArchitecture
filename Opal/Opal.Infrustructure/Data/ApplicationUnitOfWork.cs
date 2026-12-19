using Microsoft.EntityFrameworkCore;
using Opal.Application.Contracts;
using Opal.Application.Contracts.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Opal.Infrustructure.Data
{
    public class ApplicationUnitOfWork : UnitOfWork , IApplicationUnitOfWork
    {
        public IEmployeeRepository Employees { get; private set; }
        public ApplicationUnitOfWork(ApplicationDbContext context , IEmployeeRepository employeeRepository) : base(context)
        {
            Employees = employeeRepository;
        }
    }
}
