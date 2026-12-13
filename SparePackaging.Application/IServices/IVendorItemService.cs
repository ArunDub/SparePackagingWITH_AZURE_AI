using SparePackaging.Application.Dtos;
using SparePackaging.Application.ViewModels;
using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.IServices
{
    public interface IVendorItemService:IService<VendorItem,VendorItemDto,VendorItemVm>
    {
        public Task<List<VendorItemVm>> GetVendorItemByvendorCodeAsync(int VendorCode); 
    }
}
