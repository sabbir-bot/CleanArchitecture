using System;
using System.Collections.Generic;
using System.Text;

namespace Opal.Domain.Contracts
{
    public interface IRepository<TAggregateRoot , Tkey>
        where TAggregateRoot: class , IAggregateRoot<Tkey>
        where Tkey : IComparable<Tkey>
    {
        public void Add (TAggregateRoot aggregateRoot );
    }
}
