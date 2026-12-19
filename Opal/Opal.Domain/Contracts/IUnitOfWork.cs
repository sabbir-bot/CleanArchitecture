using System;
using System.Collections.Generic;
using System.Text;

namespace Opal.Domain.Contracts
{
    public interface IUnitOfWork
    {
        void Save();
    }
}
