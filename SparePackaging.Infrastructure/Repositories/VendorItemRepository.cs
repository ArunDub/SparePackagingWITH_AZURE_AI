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
            return await _context.VendorItems.Where(x => x.VendorId == VendorId).ToListAsync();
            //var data = await
            //    (
            //    from a in _context.VendorItems join b in _context.VendorMaster on a.VendorId equals b.VendorId where a.VendorId == VendorId select a

            //    ).ToListAsync();
            //return data;
        }
    }
}
