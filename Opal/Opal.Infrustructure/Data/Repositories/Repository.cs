using Microsoft.EntityFrameworkCore;
using Opal.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Opal.Infrustructure.Data.Repositories
{
    public abstract class Repository<TAggregateRoot, Tkey> : IRepository<TAggregateRoot, Tkey>, IDisposable
        where TAggregateRoot : class, IAggregateRoot<Tkey>
        where Tkey : IComparable<Tkey>
    {
        private readonly DbContext _context;
        private readonly DbSet<TAggregateRoot> _dbSet;
        public Repository(DbContext context) 
        {
            _context = context;
            _dbSet = context.Set<TAggregateRoot>();
        }

        public void Add(TAggregateRoot aggregateRoot)
        {
            _dbSet.Add(aggregateRoot);
        }
        public void Dispose()
        {
            _context?.Dispose();
        }
    } 
}
