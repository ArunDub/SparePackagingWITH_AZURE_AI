using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using SparePackaging.Infrastructure.AppdbContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbcontext _context;
        public IVendorMaster VendorMaster { get; }
        public IVendorItem VendorItem { get; }
        public IRefreshTokenRepository RefreshTokenRepository { get; }
        public UnitOfWork(AppDbcontext context)
        {
            _context = context;
            VendorMaster = new VendorMasterRepository(_context);
            VendorItem = new VendorItemRepository(_context);
            RefreshTokenRepository = new RefreshTokenRepository(_context);
        }
        

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveChangesAsync()
        {
          return  await _context.SaveChangesAsync();
        }
    }
}
