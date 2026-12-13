using AutoMapper;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.IServices;
using SparePackaging.Application.ViewModels;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.Services
{
    public class VendorItemService : Service<VendorItem, VendorItemDto, VendorItemVm>, IVendorItemService
    {
        public VendorItemService(IUnitOfWork unitOfwork, IMapper mapper, IRepository<VendorItem> repository) : base(unitOfwork, mapper, repository)
        {
        }

        public async Task<List<VendorItemVm>> GetVendorItemByvendorCodeAsync(int  VendorCode)
        {
            if (VendorCode<=0)
            {
                return new List<VendorItemVm>();
            }
            else
            {
                var data = await _unitOfwork.VendorItem.GetVendorItembyVendorCode(VendorCode);
                var Record = _mapper.Map<List<VendorItemVm>>(data);
                return Record;
            }

        }
    }
}
