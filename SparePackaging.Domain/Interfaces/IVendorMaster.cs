using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Domain.Interfaces
{
    public interface IVendorMaster:IRepository<VendorMaster>
    {
       Task <VendorMaster?> GetVendorMasterbyVendorCode(string  vendorId); 
    }
}
