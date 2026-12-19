using System;
using System.Collections.Generic;
using System.Text;

namespace Opal.Domain.Contracts
{
    public interface IAggregateRoot<Tkey>
    {
        public Tkey Id { get; set; }

    }
}
