using Microsoft.EntityFrameworkCore;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using SparePackaging.Infrastructure.AppdbContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Infrastructure.Repositories
{
    public class VendorMasterRepository : Repository<VendorMaster>, IVendorMaster
    {
        //kyon ki AppDbcontext iske basemodel (Repository) me hai to wahin se le liye
        public VendorMasterRepository(AppDbcontext context) : base(context)
        {
        }      

        public async Task<VendorMaster?> GetVendorMasterbyVendorCode(string  vendorId)
        {
            return await _context.VendorMaster.Where(x => x.VendorCode==vendorId).FirstOrDefaultAsync();

        }        
    }
}
