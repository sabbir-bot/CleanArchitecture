using Opal.Application.Contracts.Repositories;
using Opal.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Opal.Application.Contracts
{
    public interface IApplicationUnitOfWork : IUnitOfWork
    {
        public IEmployeeRepository Employees { get; }
    }
}
