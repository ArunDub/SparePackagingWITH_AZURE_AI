using AutoMapper;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.IServices;
using SparePackaging.Application.ViewModels;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace SparePackaging.Application.Services
{
    public class VendorMasterService : Service<VendorMaster, VendorMasterDto, VendorMasterVm>,IVendorMasterRepository
    {
        public VendorMasterService(IUnitOfWork unitOfwork, IMapper mapper, IRepository<VendorMaster> repository) : base(unitOfwork, mapper, repository)
        {
        }

        public async Task<VendorMasterVm> GetVendorMasterByVendorCodeAsync(string Vendorcode)
        {
            if (Vendorcode == null)
            {
                return null;
            }
            else
            {
                var data = await _unitOfwork.VendorMaster.GetVendorMasterbyVendorCode(Vendorcode);
                if (data == null)
                    return null;
                var model = _mapper.Map<VendorMasterVm>(data);
                return model;
            }
        }
    }
}
