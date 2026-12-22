using AutoMapper;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.IServices;
using SparePackaging.Application.ViewModels;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;

namespace SparePackaging.Application.Services
{
    public class PackagingService : IPackagingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PackagingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<int> SaveDraftAsync(PackagingEntryDto dto,int vendorId,string userId)
        {
            // 1. Update existing draft
            if (dto.Id.HasValue)
            {
                return await UpdateDraftAsync(dto, vendorId, userId);
            }

            // 2. Verify vendor ownership
            var vendorItems = await _unitOfWork.VendorItem.GetVendorItembyVendorCode(vendorId);

            if (!vendorItems.Any(x => x.Id == dto.VendorItemId))
            {
                throw new UnauthorizedAccessException("Invalid vendor item.");
            }

            // 3. Check existing draft
            if (await _unitOfWork.PackagingMaster.DraftExistsAsync(dto.VendorItemId))
            {
                throw new ArgumentException("A draft already exists for this item. " +"Please edit the existing draft.");
            }

            // 4. Map complete packaging document
            var entity = _mapper.Map<PackagingMaster>(dto);

            entity.Status = "Draft";
            entity.CreatedBy = userId;

            // 5. Handle optional tertiary packaging
            if (!dto.IsTertiary)
            {
                entity.TertiaryPackaging = null;
            }

            // 6. Define valid additional packaging types
            var normalTypes = new Dictionary<int, string>
                {
                    { 1, "Bubble Sheet" },
                    { 2, "EPE Bag" },
                    { 3, "Bubble Bag" },
                    { 4, "EPE Foam" },
                    { 5, "Poly Bag" },
                    { 6, "VCI Bag" },
                    { 7, "Anti Rust Paper" },
                    { 8, "Silica Gel" }
                };

            // 7. Get selected additional packaging
            var selectedItems = entity.AdditionalPackagings.Where(x => x.IsSelected).ToList();

            // 8. Validate packaging types
            foreach (var item in selectedItems)
            {
                if (!normalTypes.TryGetValue(item.ValueId, out var typeName))
                {
                    throw new ArgumentException( "Invalid additional packaging type.");
                }

                item.ValueName = typeName;
            }

            // 9. Prevent duplicate additional packaging types
            if (selectedItems.GroupBy(x => x.ValueId).Any(g => g.Count() > 1))
            {
                throw new ArgumentException("Duplicate additional packaging type.");
            }

            entity.AdditionalPackagings = selectedItems;

            // 10. Handle Others Packaging
            if (dto.IsOtherSelected)
            {
                var others = _mapper.Map<AdditionalPackaging>(dto.OthersPackaging ?? new OthersPackagingDto());

                entity.AdditionalPackagings.Add(others);
            }

            // 11. Set audit fields for Vendor Information
            if (entity.VendorInformation != null)
            {
                entity.VendorInformation.CreatedBy = userId;
            }

            // 12. Set audit fields for Primary Packaging
            if (entity.PrimaryPackaging != null)
            {
                entity.PrimaryPackaging.CreatedBy = userId;
            }

            // 13. Set audit fields for Secondary Packaging
            if (entity.SecondaryPackaging != null)
            {
                entity.SecondaryPackaging.CreatedBy = userId;
            }

            // 14. Set audit fields for Tertiary Packaging
            if (entity.TertiaryPackaging != null)
            {
                entity.TertiaryPackaging.CreatedBy = userId;
            }

            // 15. Set audit fields for Corrugated Packaging
            if (entity.Additional11Packaging != null)
            {
                entity.Additional11Packaging.CreatedBy = userId;
            }

            // 16. Set audit fields for Additional Packaging
            foreach (var item in entity.AdditionalPackagings)
            {
                item.CreatedBy = userId;
            }

            // 17. Create packaging document
            _unitOfWork.PackagingMaster.Create(entity);

            // 18. Save all changes
            await _unitOfWork.SaveChangesAsync();

            // 19. Return generated ID
            return entity.Id;
        }
        public async Task<PackagingEntryVm?> GetByIdAsync(int id, int vendorId)
        {
            var entity = await _unitOfWork.PackagingMaster.GetWithDetailsAsync(id, vendorId);

            if (entity == null)
                return null;
            return _mapper.Map<PackagingEntryVm>(entity);
        }
        private async Task<PackagingMaster> GetEditableDraftAsync(int id, int vendorId)
        {
            var entity = await _unitOfWork.PackagingMaster.GetWithDetailsAsync(id, vendorId);

            if (entity == null)
            {
                throw new UnauthorizedAccessException("Invalid packaging document.");
            }

            if (entity.Status != "Draft")
            {
                throw new ArgumentException("Only draft documents can be updated.");
            }

            return entity;
        }

        private void UpdateBasicSections(PackagingEntryDto dto,PackagingMaster entity,string userId)
        {
            var now = DateTime.UtcNow;

            // Vendor Information
            if (dto.VendorInformation != null)
            {
                if (entity.VendorInformation == null)
                {
                    entity.VendorInformation =_mapper.Map<VendorInformation>(dto.VendorInformation);

                    entity.VendorInformation.CreatedBy = userId;
                    entity.VendorInformation.CreatedDate = now;
                }
                else
                {
                    _mapper.Map(dto.VendorInformation,entity.VendorInformation);

                    entity.VendorInformation.ModifiedBy = userId;
                    entity.VendorInformation.ModifiedDate = now;
                }
            }

            // Primary Packaging
            if (dto.PrimaryPackaging != null)
            {
                if (entity.PrimaryPackaging == null)
                {
                    entity.PrimaryPackaging = _mapper.Map<PrimaryPackaging>(dto.PrimaryPackaging);

                    entity.PrimaryPackaging.CreatedBy = userId;
                    entity.PrimaryPackaging.CreatedDate = now;
                }
                else
                {
                    _mapper.Map(dto.PrimaryPackaging,entity.PrimaryPackaging);

                    entity.PrimaryPackaging.ModifiedBy = userId;
                    entity.PrimaryPackaging.ModifiedDate = now;
                }
            }

            // Secondary Packaging
            if (dto.SecondaryPackaging != null)
            {
                if (entity.SecondaryPackaging == null)
                {
                    entity.SecondaryPackaging =_mapper.Map<SecondaryPackaging>(dto.SecondaryPackaging);

                    entity.SecondaryPackaging.CreatedBy = userId;
                    entity.SecondaryPackaging.CreatedDate = now;
                }
                else
                {
                    _mapper.Map(dto.SecondaryPackaging,entity.SecondaryPackaging);

                    entity.SecondaryPackaging.ModifiedBy = userId;
                    entity.SecondaryPackaging.ModifiedDate = now;
                }
            }
        }


        private void UpdateAdditionalPackagings( PackagingEntryDto dto, PackagingMaster entity,string userId)
        {
            var now = DateTime.UtcNow;

            var normalTypes = new Dictionary<int, string>
                {
                    { 1, "Bubble Sheet" },
                    { 2, "EPE Bag" },
                    { 3, "Bubble Bag" },
                    { 4, "EPE Foam" },
                    { 5, "Poly Bag" },
                    { 6, "VCI Bag" },
                    { 7, "Anti Rust Paper" },
                    { 8, "Silica Gel" }
                };

            // 1. Get selected packaging types
            var selectedItems = dto.AdditionalPackagings.Where(x => x.IsSelected).ToList();

            // 2. Validate packaging types
            if (selectedItems.Any(x => !normalTypes.ContainsKey(x.ValueId)))
            {
                throw new ArgumentException("Invalid additional packaging type.");
            }

            // 3. Check duplicate packaging types
            if (selectedItems.GroupBy(x => x.ValueId).Any(g => g.Count() > 1))
            {
                throw new ArgumentException("Duplicate additional packaging type.");
            }

            var selectedIds = selectedItems.Select(x => x.ValueId).ToHashSet();

            if (dto.IsOtherSelected)
            {
                selectedIds.Add(12);
            }

            // 4. Find deselected packaging records
            var removedItems = entity.AdditionalPackagings.Where(x => !selectedIds.Contains(x.ValueId)).ToList();

            // 5. Check saved images before deleting
            if (removedItems.Any(x => x.Images.Count > 0))
            {
                throw new ArgumentException("Additional packaging has saved images.");
            }

            // 6. Delete deselected packaging
            foreach (var item in removedItems)
            {
                _unitOfWork.PackagingMaster.DeleteAdditionalPackaging(item);

                entity.AdditionalPackagings.Remove(item);
            }

            // 7. Insert or update normal packaging
            foreach (var item in selectedItems)
            {
                var existing = entity.AdditionalPackagings.FirstOrDefault(x => x.ValueId == item.ValueId);

                if (existing == null)
                {
                    var newItem = _mapper.Map<AdditionalPackaging>(item);

                    newItem.ValueName = normalTypes[item.ValueId];
                    newItem.CreatedBy = userId;
                    newItem.CreatedDate = now;

                    entity.AdditionalPackagings.Add(newItem);
                }
                else
                {
                    _mapper.Map(item, existing);

                    existing.ValueName = normalTypes[item.ValueId];
                    existing.ModifiedBy = userId;
                    existing.ModifiedDate = now;
                }
            }

            // 8. Insert or update Others Packaging
            if (dto.IsOtherSelected)
            {
                var othersDto = dto.OthersPackaging?? new OthersPackagingDto();

                var existing = entity.AdditionalPackagings.FirstOrDefault(x => x.ValueId == 12);

                if (existing == null)
                {
                    var newItem =_mapper.Map<AdditionalPackaging>(othersDto);

                    newItem.CreatedBy = userId;
                    newItem.CreatedDate = now;

                    entity.AdditionalPackagings.Add(newItem);
                }
                else
                {
                    _mapper.Map(othersDto, existing);

                    existing.ModifiedBy = userId;
                    existing.ModifiedDate = now;
                }
            }
        }

        private void UpdateOptionalSections(PackagingEntryDto dto,PackagingMaster entity, string userId)
        {
            var now = DateTime.UtcNow;

            // Tertiary Packaging
            entity.IsTertiary = dto.IsTertiary;

            if (!dto.IsTertiary)
            {
                if (entity.TertiaryPackaging != null)
                {
                    if (entity.TertiaryPackaging.Images.Count > 0)
                        throw new ArgumentException("Tertiary packaging has saved images.");

                    _unitOfWork.PackagingMaster .DeleteTertiaryPackaging(entity.TertiaryPackaging);

                    entity.TertiaryPackaging = null;
                }
            }
            else if (dto.TertiaryPackaging != null)
            {
                if (entity.TertiaryPackaging == null)
                {
                    entity.TertiaryPackaging =_mapper.Map<TertiaryPackaging>(dto.TertiaryPackaging);

                    entity.TertiaryPackaging.CreatedBy = userId;
                    entity.TertiaryPackaging.CreatedDate = now;
                }
                else
                {
                    _mapper.Map(dto.TertiaryPackaging, entity.TertiaryPackaging);

                    entity.TertiaryPackaging.ModifiedBy = userId;
                    entity.TertiaryPackaging.ModifiedDate = now;
                }
            }

            // Corrugated Packaging
            if (dto.Additional11Packaging == null)
            {
                if (entity.Additional11Packaging != null)
                {
                    if (entity.Additional11Packaging.Images.Count > 0)
                        throw new ArgumentException("Corrugated packaging has saved images.");

                    _unitOfWork.PackagingMaster.DeleteAdditional11Packaging(entity.Additional11Packaging);

                    entity.Additional11Packaging = null;
                }
            }
            else
            {
                if (entity.Additional11Packaging == null)
                {
                    entity.Additional11Packaging = _mapper.Map<Additional11Packaging>(dto.Additional11Packaging);

                    entity.Additional11Packaging.CreatedBy = userId;
                    entity.Additional11Packaging.CreatedDate = now;
                }
                else
                {
                    _mapper.Map(dto.Additional11Packaging,entity.Additional11Packaging);

                    entity.Additional11Packaging.ModifiedBy = userId;
                    entity.Additional11Packaging.ModifiedDate = now;
                }
            }
        }
        private async Task<int> UpdateDraftAsync(PackagingEntryDto dto,int vendorId, string userId)
        {
            // 1. Get existing editable draft
            var entity = await GetEditableDraftAsync(dto.Id.Value, vendorId);

            // 2. Prevent changing vendor item
            if (entity.VendorItemId != dto.VendorItemId)
            {
                throw new ArgumentException("Vendor item cannot be changed.");
            }

            // 3. Update basic sections
            UpdateBasicSections(dto, entity, userId);

            // 4. Update optional sections
            UpdateOptionalSections(dto, entity, userId);

            // 5. Update additional packaging
            UpdateAdditionalPackagings(dto, entity, userId);

            // 6. Update audit fields
            entity.ModifiedBy = userId;
            entity.ModifiedDate = DateTime.UtcNow;

            // 7. Save all changes
            await _unitOfWork.SaveChangesAsync();

            return entity.Id;
        }
        public async Task<List<PackagingDraftVm>> GetDraftsAsync(int vendorId)
        {
            var entities = await _unitOfWork.PackagingMaster.GetDraftsByVendorAsync(vendorId);

            return _mapper.Map<List<PackagingDraftVm>>(entities);
        }
    }
}