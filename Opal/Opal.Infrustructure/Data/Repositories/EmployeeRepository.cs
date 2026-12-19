using Microsoft.EntityFrameworkCore;
using Opal.Application.Contracts.Repositories;
using Opal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Opal.Infrustructure.Data.Repositories
{
    public class EmployeeRepository : Repository<Employee, Guid>, IEmployeeRepository
    {
        public EmployeeRepository(DbContext context) : base(context)
        {

        }
    }
}
