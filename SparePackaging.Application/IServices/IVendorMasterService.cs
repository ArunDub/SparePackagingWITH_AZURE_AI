using SparePackaging.Application.Dtos;
using SparePackaging.Application.ViewModels;
using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace SparePackaging.Application.IServices
{
    public interface IVendorMasterRepository: IService<VendorMaster, VendorMasterDto,VendorMasterVm>
    {
        public Task<VendorMasterVm> GetVendorMasterByVendorCodeAsync(string  Vendorcode); 
    }
}
