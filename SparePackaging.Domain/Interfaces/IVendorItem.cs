using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Domain.Interfaces
{
    public interface IVendorItem :IRepository<VendorItem>
    {
        public Task <IEnumerable<VendorItem>>GetVendorItembyVendorCode(int VendorId);  
    }
}
