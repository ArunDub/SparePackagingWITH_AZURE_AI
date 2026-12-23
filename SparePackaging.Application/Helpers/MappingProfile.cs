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
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //for Vendor master
            CreateMap<VendorMasterDto, VendorMaster>();
            CreateMap<VendorMaster, VendorMasterVm>();
            CreateMap<VendorMaster, DropdownVM>().ForMember(dest => dest.Text, opt => { opt.MapFrom(src => src.VendorId); });
            //CreateMap<VendorMasterDto, VendorMasterVm>();
            //for Vendor Item
            CreateMap<VendorItemDto, VendorItem>();
            CreateMap<VendorItem, VendorItemVm>().ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.VendorMaster.VendorName));
            //CreateMap<VendorItemDto, VendorItemVm>();

            CreateMap<VendorInformationDto, VendorInformation>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.PackagingMasterId, opt => opt.Ignore())
            .ForMember(d => d.CreatedDate, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedDate, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.PackagingMaster, opt => opt.Ignore())
            .ForMember(d => d.CountryMaster, opt => opt.Ignore());

            CreateMap<PackagingEntryDto, PackagingMaster>()
           .ForMember(d => d.Id, opt => opt.Ignore())
           .ForMember(d => d.DocumentId, opt => opt.Ignore())
           .ForMember(d => d.Status, opt => opt.Ignore())
           .ForMember(d => d.CreatedDate, opt => opt.Ignore())
           .ForMember(d => d.CreatedBy, opt => opt.Ignore())
           .ForMember(d => d.ModifiedDate, opt => opt.Ignore())
           .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
           .ForMember(d => d.VendorItem, opt => opt.Ignore());

            CreateMap<PrimaryPackagingDto, PrimaryPackaging>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.PackagingMasterId, opt => opt.Ignore())
            .ForMember(d => d.CreatedDate, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedDate, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.PackagingMaster, opt => opt.Ignore())
            .ForMember(d => d.Images, opt => opt.Ignore());

            CreateMap<SecondaryPackagingDto, SecondaryPackaging>()
           .ForMember(d => d.Id, opt => opt.Ignore())
           .ForMember(d => d.PackagingMasterId, opt => opt.Ignore())
           .ForMember(d => d.CreatedDate, opt => opt.Ignore())
           .ForMember(d => d.CreatedBy, opt => opt.Ignore())
           .ForMember(d => d.ModifiedDate, opt => opt.Ignore())
           .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
           .ForMember(d => d.PackagingMaster, opt => opt.Ignore())
           .ForMember(d => d.Images, opt => opt.Ignore());

            CreateMap<TertiaryPackagingDto, TertiaryPackaging>()
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.PackagingMasterId, opt => opt.Ignore())
                .ForMember(d => d.CreatedDate, opt => opt.Ignore())
                .ForMember(d => d.CreatedBy, opt => opt.Ignore())
                .ForMember(d => d.ModifiedDate, opt => opt.Ignore())
                .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
                .ForMember(d => d.PackagingMaster, opt => opt.Ignore())
                .ForMember(d => d.Images, opt => opt.Ignore());

            CreateMap<AdditionalPackagingDto, AdditionalPackaging>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.PackagingMasterId, opt => opt.Ignore())
            .ForMember(d => d.CreatedDate, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedDate, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.PackagingMaster, opt => opt.Ignore())
            .ForMember(d => d.Images, opt => opt.Ignore())

            // Fields applicable only for Others
            .ForMember(d => d.HeightValue, opt => opt.Ignore())
            .ForMember(d => d.NoOfPly, opt => opt.Ignore())
            .ForMember(d => d.NoOfSemiCraft, opt => opt.Ignore())
            .ForMember(d => d.NoOfVirginCraft, opt => opt.Ignore())
            .ForMember(d => d.FluteCombination, opt => opt.Ignore())
            .ForMember(d => d.BoxGSM, opt => opt.Ignore())
            .ForMember(d => d.BurstingStrength, opt => opt.Ignore())
            .ForMember(d => d.Moisture, opt => opt.Ignore());

            CreateMap<Additional11PackagingDto, Additional11Packaging>()
    .ForMember(d => d.Id, opt => opt.Ignore())
    .ForMember(d => d.PackagingMasterId, opt => opt.Ignore())
    .ForMember(d => d.CreatedDate, opt => opt.Ignore())
    .ForMember(d => d.CreatedBy, opt => opt.Ignore())
    .ForMember(d => d.ModifiedDate, opt => opt.Ignore())
    .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
    .ForMember(d => d.PackagingMaster, opt => opt.Ignore())
    .ForMember(d => d.Images, opt => opt.Ignore());


            CreateMap<OthersPackagingDto, AdditionalPackaging>()
    .ForMember(d => d.ValueId, opt => opt.MapFrom(s => 12))
    .ForMember(d => d.ValueName, opt => opt.MapFrom(s => "Others"))
    .ForMember(d => d.IsSelected, opt => opt.MapFrom(s => true))
    .ForMember(d => d.Id, opt => opt.Ignore())
    .ForMember(d => d.PackagingMasterId, opt => opt.Ignore())
    .ForMember(d => d.CreatedDate, opt => opt.Ignore())
    .ForMember(d => d.CreatedBy, opt => opt.Ignore())
    .ForMember(d => d.ModifiedDate, opt => opt.Ignore())
    .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
    .ForMember(d => d.PackagingMaster, opt => opt.Ignore())
    .ForMember(d => d.Images, opt => opt.Ignore())
    .ForMember(d => d.ThicknessValue, opt => opt.Ignore());


            CreateMap<VendorInformation, VendorInformationDto>();

            CreateMap<PrimaryPackaging, PrimaryPackagingDto>();

            CreateMap<SecondaryPackaging, SecondaryPackagingDto>();

            CreateMap<TertiaryPackaging, TertiaryPackagingDto>();

            CreateMap<AdditionalPackaging, AdditionalPackagingDto>();

            CreateMap<Additional11Packaging, Additional11PackagingDto>();

            CreateMap<AdditionalPackaging, OthersPackagingDto>();
            CreateMap<CountryMaster, CountryMasterVm>();

            CreateMap<PackagingImage, PackagingImageDto>()
                .ForMember(d => d.ExistingImageId,
                    opt => opt.MapFrom(s => s.Id))
                .ForMember(d => d.UploadToken,
                    opt => opt.Ignore());
            CreateMap<PackagingMaster, PackagingSubmittedVm>()

    .ForMember(d => d.VendorCode,
        opt => opt.MapFrom(
            s => s.VendorItem.VendorMaster.VendorCode))

    .ForMember(d => d.ItemCode,
        opt => opt.MapFrom(
            s => s.VendorItem.ItemCode))

    .ForMember(d => d.ItemDescription,
        opt => opt.MapFrom(
            s => s.VendorItem.ItemDescription))

    .ForMember(d => d.SubmittedDate,
        opt => opt.MapFrom(
            s => s.ModifiedDate ?? s.CreatedDate));

            CreateMap<PackagingMaster, PackagingEntryVm>().ForMember(d => d.VendorCode,
        opt => opt.MapFrom(s => s.VendorItem.VendorMaster.VendorCode))

    .ForMember(d => d.ItemCode,
        opt => opt.MapFrom(s => s.VendorItem.ItemCode))

    .ForMember(d => d.AdditionalPackagings,
        opt => opt.MapFrom(s => s.AdditionalPackagings
            .Where(x => x.ValueId >= 1 &&
                        x.ValueId <= 8 &&
                        x.IsSelected)))

    .ForMember(d => d.IsOtherSelected,
        opt => opt.MapFrom(s => s.AdditionalPackagings
            .Any(x => x.ValueId == 12 && x.IsSelected)))

    .ForMember(d => d.OthersPackaging,
        opt => opt.MapFrom(s => s.AdditionalPackagings
            .FirstOrDefault(x => x.ValueId == 12 && x.IsSelected)));



            CreateMap<PackagingMaster, PackagingDraftVm>()

    .ForMember(d => d.VendorCode,
        opt => opt.MapFrom(s => s.VendorItem.VendorMaster.VendorCode))

    .ForMember(d => d.ItemCode,
        opt => opt.MapFrom(s => s.VendorItem.ItemCode))

    .ForMember(d => d.ItemDescription,
        opt => opt.MapFrom(s => s.VendorItem.ItemDescription));

        }

    }

}
