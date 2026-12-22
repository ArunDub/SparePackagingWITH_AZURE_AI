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

        public async Task<List<VendorItemVm>> GetVendorItemByvendorCodeAsync(int VendorCode)
        {
            if (VendorCode <= 0)
            {
                return new List<VendorItemVm>();
            }

            // 1. Get vendor items
            var vendorItems = await _unitOfwork.VendorItem.GetVendorItembyVendorCode(VendorCode);

            // 2. Map vendor items
            var records = _mapper.Map<List<VendorItemVm>>(vendorItems);

            // 3. Get packaging documents
            var documents = await _unitOfwork.PackagingMaster.GetDocumentsByVendorAsync(VendorCode);

            // 4. Group documents by VendorItemId
            var documentLookup = documents.ToLookup(x => x.VendorItemId);

            // 5. Assign packaging details
            foreach (var item in records)
            {
                var itemDocuments = documentLookup[item.Id];

                var draft = itemDocuments.FirstOrDefault(x => x.Status == "Draft");

                var final = itemDocuments.FirstOrDefault(x => x.Status != "Draft" && !string.IsNullOrWhiteSpace(x.DocumentId));

                item.DraftId = draft?.Id;

                item.FinalPackagingId = final?.Id;

                item.DocumentId = final?.DocumentId;

                item.PackagingStatus = draft?.Status?? final?.Status?? "Not Created";

                item.IsTertiary = draft?.IsTertiary?? final?.IsTertiary?? item.IsTertiary;
            }

            return records;
        }
    }
}
