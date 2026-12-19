using Opal.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Opal.Domain.Entities
{
    public class Employee : IAggregateRoot<Guid>
    {
        public Guid Id { get; set; }    
        public string Name { get; set; }
        public string Designation { get; set; }

        public int Salary { get; set; }
    }
}
