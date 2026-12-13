using Microsoft.EntityFrameworkCore;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Infrastructure.AppdbContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Infrastructure.Repositories
{
    public class Repository<Tmodel> : IRepository<Tmodel> where Tmodel : class
    {
        protected readonly AppDbcontext _context;

        public Repository(AppDbcontext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tmodel>> Get()
        {          

            return await _context.Set<Tmodel>().ToListAsync();
        }

        public async Task<Tmodel?> Get(string Id)
        {
            return await _context.Set<Tmodel>().FindAsync(Id);
        }
        public void Create(Tmodel model)
        {
            _context.Set<Tmodel>().Add(model);
        }
        public void Update(Tmodel model)
        {
            _context.Set<Tmodel>().Update(model);
        }
        public void Delete(Tmodel model)
        {
            _context.Set<Tmodel>().Remove(model);
        }
    }
}
