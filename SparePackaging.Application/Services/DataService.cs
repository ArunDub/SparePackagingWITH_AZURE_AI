using AutoMapper;
using SparePackaging.Application.IServices;
using SparePackaging.Application.Services;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;

public class DataService : IDataService
{
    private readonly IUnitOfWork _unitOfwork;
    private readonly IMapper _mapper;

    public IVendorItemService VendorItemService { get; }

    public IVendorMasterRepository VendorMasterService { get; }

    public IPackagingService PackagingService { get; }

    public ICountryMasterService CountryMasterService { get; }


    public DataService(
        IUnitOfWork unitOfwork,
        IMapper mapper,
        IRepository<VendorMaster> VendorMasterRepo,
        IRepository<VendorItem> VendorItemRepo,
        IImageStorageService imageStorageService)
    {
        _unitOfwork = unitOfwork;

        _mapper = mapper;


        VendorMasterService = new VendorMasterService(
            _unitOfwork,
            _mapper,
            VendorMasterRepo);


        VendorItemService = new VendorItemService(
            _unitOfwork,
            _mapper,
            VendorItemRepo);


        PackagingService = new PackagingService(
            _unitOfwork,
            _mapper,
            imageStorageService);


        CountryMasterService = new CountryMasterService(
            _unitOfwork,
            _mapper);
    }
}