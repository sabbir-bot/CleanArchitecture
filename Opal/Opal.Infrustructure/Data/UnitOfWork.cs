using Microsoft.EntityFrameworkCore;
using Opal.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Opal.Infrustructure.Data
{
    public abstract class UnitOfWork : IUnitOfWork , IDisposable
    {
        private readonly DbContext _context;
        public UnitOfWork(DbContext context) 
        { 
            _context = context;
        }
        public void Save()
        {
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
