using Opal.Domain.Contracts;
using Opal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Opal.Application.Contracts.Repositories
{
    public interface IEmployeeRepository: IRepository<Employee, Guid>
    {
         
    }
}
