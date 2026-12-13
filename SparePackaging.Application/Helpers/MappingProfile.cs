using AutoMapper;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.ViewModels;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.Helpers
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            //for Vendor master
            CreateMap<VendorMasterDto,VendorMaster>();
            CreateMap<VendorMaster, VendorMasterVm>();
            CreateMap<VendorMaster, DropdownVM>().ForMember(dest => dest.Text, opt => { opt.MapFrom(src => src.VendorId); });
            //CreateMap<VendorMasterDto, VendorMasterVm>();
            //for Vendor Item
            CreateMap<VendorItemDto, VendorItem>();

            CreateMap<VendorItem, VendorItemVm>().ForMember(dest => dest.VendorId, opt => opt.MapFrom(src=>src.VendorMaster.VendorName));
            //CreateMap<VendorItemDto, VendorItemVm>();
        }
    }
}
