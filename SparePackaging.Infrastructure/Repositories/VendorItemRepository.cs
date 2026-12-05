using Microsoft.EntityFrameworkCore;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using SparePackaging.Infrastructure.AppdbContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Infrastructure.Repositories
{
    public class VendorItemRepository : Repository<VendorItem>, IVendorItem
    {
        public VendorItemRepository(AppDbcontext context) : base(context)
        {
        }

        public async Task<IEnumerable<VendorItem>> GetVendorItembyVendorCode(int VendorId)
        {
            return await _context.VendorItem.Where(x => x.VendorId == VendorId).ToListAsync();
        }
    }
}
