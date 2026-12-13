using AutoMapper;
using SparePackaging.Application.IServices;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.Services
{
    public class DataService : IDataService
    {
        private readonly IUnitOfWork _unitOfwork;
        private readonly IMapper _mapper;
        public IVendorItemService VendorItemService { get; }

        public IVendorMasterRepository VendorMasterService { get; }

        public DataService(IUnitOfWork unitOfwork, IMapper mapper,IRepository<VendorMaster>VendorMasterRepo,IRepository<VendorItem> VendorItemRepo)
        {
            _unitOfwork = unitOfwork;
            _mapper = mapper;
            VendorMasterService = new VendorMasterService(_unitOfwork, _mapper, VendorMasterRepo);
            VendorItemService = new VendorItemService(_unitOfwork, _mapper, VendorItemRepo);
        }

    }
}
