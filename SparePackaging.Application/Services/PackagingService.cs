using AutoMapper;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.IServices;
using SparePackaging.Application.ViewModels;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SparePackaging.Application.Services
{
    public class PackagingService : IPackagingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IImageStorageService _imageStorageService;

        public PackagingService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IImageStorageService imageStorageService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _imageStorageService = imageStorageService;
        }


        private sealed class DraftImageChanges
        {
            public List<string> NewPaths { get; } = new();

            public List<string> RemovedPaths { get; } = new();

            public HashSet<string> UploadTokens { get; } =
                new(StringComparer.OrdinalIgnoreCase);
        }


        // ==========================================
        // SAVE DRAFT
        // ==========================================

        public Task<int> SaveDraftAsync(
            PackagingEntryDto dto,
            int vendorId,
            string userId)
        {
            return SaveDocumentAsync(
                dto, vendorId, userId, false);
        }


        // ==========================================
        // FINAL SUBMIT
        // ==========================================

        public Task<int> FinalSubmitAsync(
            PackagingEntryDto dto,
            int vendorId,
            string userId)
        {
            return SaveDocumentAsync(
                dto, vendorId, userId, true);
        }


        // ==========================================
        // COMMON DOCUMENT SAVE
        // ==========================================

        private async Task<int> SaveDocumentAsync(
            PackagingEntryDto dto,
            int vendorId,
            string userId,
            bool isFinal)
        {
            if (vendorId <= 0 ||
                dto.VendorItemId <= 0 ||
                string.IsNullOrWhiteSpace(userId))
            {
                throw new UnauthorizedAccessException(
                    "Invalid vendor information.");
            }

            var changes = new DraftImageChanges();

            bool databaseSaveStarted = false;

            PackagingMaster entity;

            try
            {
                entity = dto.Id.HasValue
                    ? await PrepareExistingDraftAsync(
                        dto, vendorId, userId, changes)

                    : await PrepareNewDocumentAsync(
                        dto, vendorId, userId);

                var sections = PrepareImageSections(
                    dto, entity, isFinal);

                foreach (var section in sections)
                {
                    await SyncSectionImagesAsync(
                        section.Images,
                        section.Destination,
                        section.SectionKey,
                        vendorId,
                        dto.VendorItemId,
                        userId,
                        isFinal,
                        changes);
                }

                if (isFinal)
                {
                    if (string.IsNullOrWhiteSpace(
                        entity.DocumentId))
                    {
                        var documentInfo =
                            await _unitOfWork.PackagingMaster
                            .GetNextDocumentSequenceAsync(
                                dto.VendorItemId,
                                vendorId);

                        entity.DocumentId =
                            $"{documentInfo.VendorCode}-" +
                            $"{documentInfo.ItemCode}-" +
                            $"{documentInfo.Sequence:D6}";
                    }

                    entity.Status = "Submitted";
                    entity.ModifiedBy = userId;
                    entity.ModifiedDate = DateTime.UtcNow;
                }

                if (!dto.Id.HasValue)
                {
                    _unitOfWork.PackagingMaster.Create(entity);
                }

                databaseSaveStarted = true;

                await _unitOfWork.SaveChangesAsync();
            }
            catch
            {
                if (!databaseSaveStarted)
                {
                    foreach (var path in changes.NewPaths.Distinct())
                    {
                        TryRemoveStoredImage(path);
                    }
                }
                else
                {
                    System.Diagnostics.Trace.TraceError(
                        "Database save failed. Reconcile image files: {0}",
                        string.Join(", ", changes.NewPaths));
                }

                throw;
            }

            // Remove superseded files only after successful DB save.
            foreach (var path in changes.RemovedPaths.Distinct())
            {
                TryRemoveStoredImage(path);
            }

            foreach (var token in changes.UploadTokens)
            {
                try
                {
                    await _imageStorageService.RemoveTemporaryAsync(
                        token, vendorId, userId);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceWarning(
                        $"Temporary image cleanup failed: {ex.Message}");
                }
            }

            return entity.Id;
        }


        // ==========================================
        // PREPARE NEW DOCUMENT
        // ==========================================

        private async Task<PackagingMaster> PrepareNewDocumentAsync(
            PackagingEntryDto dto,
            int vendorId,
            string userId)
        {
            var vendorItems =
                await _unitOfWork.VendorItem
                    .GetVendorItembyVendorCode(vendorId);

            if (!vendorItems.Any(
                x => x.Id == dto.VendorItemId))
            {
                throw new UnauthorizedAccessException(
                    "Invalid vendor item.");
            }

            if (await _unitOfWork.PackagingMaster
                .DraftExistsAsync(dto.VendorItemId))
            {
                throw new ArgumentException(
                    "A draft already exists for this item. " +
                    "Please edit the existing draft.");
            }

            var entity = _mapper.Map<PackagingMaster>(dto);

            entity.Status = "Draft";
            entity.CreatedBy = userId;

            if (!dto.IsTertiary)
            {
                entity.TertiaryPackaging = null;
            }

            var normalTypes = GetNormalTypes();

            var selectedItems = entity.AdditionalPackagings
                .Where(x => x.IsSelected)
                .ToList();

            foreach (var item in selectedItems)
            {
                if (!normalTypes.TryGetValue(
                    item.ValueId, out var typeName))
                {
                    throw new ArgumentException(
                        "Invalid additional packaging type.");
                }

                item.ValueName = typeName;
            }

            if (selectedItems.GroupBy(x => x.ValueId)
                .Any(g => g.Count() > 1))
            {
                throw new ArgumentException(
                    "Duplicate additional packaging type.");
            }

            entity.AdditionalPackagings = selectedItems;

            if (dto.IsOtherSelected)
            {
                var others = _mapper.Map<AdditionalPackaging>(
                    dto.OthersPackaging ??
                    new OthersPackagingDto());

                entity.AdditionalPackagings.Add(others);
            }

            if (entity.VendorInformation != null)
            {
                entity.VendorInformation.CreatedBy = userId;
            }

            if (entity.PrimaryPackaging != null)
            {
                entity.PrimaryPackaging.CreatedBy = userId;
            }

            if (entity.SecondaryPackaging != null)
            {
                entity.SecondaryPackaging.CreatedBy = userId;
            }

            if (entity.TertiaryPackaging != null)
            {
                entity.TertiaryPackaging.CreatedBy = userId;
            }

            if (entity.Additional11Packaging != null)
            {
                entity.Additional11Packaging.CreatedBy = userId;
            }

            foreach (var item in entity.AdditionalPackagings)
            {
                item.CreatedBy = userId;
            }

            return entity;
        }


        // ==========================================
        // PREPARE EXISTING DRAFT
        // ==========================================

        private async Task<PackagingMaster> PrepareExistingDraftAsync(
            PackagingEntryDto dto,
            int vendorId,
            string userId,
            DraftImageChanges changes)
        {
            if (!dto.Id.HasValue)
            {
                throw new ArgumentException(
                    "Draft ID is required.");
            }

            var entity = await GetEditableDraftAsync(
                dto.Id.Value, vendorId);

            if (entity.VendorItemId != dto.VendorItemId)
            {
                throw new ArgumentException(
                    "Vendor item cannot be changed.");
            }

            UpdateBasicSections(dto, entity, userId);

            UpdateOptionalSections(
                dto, entity, userId, changes);

            UpdateAdditionalPackagings(
                dto, entity, userId, changes);

            entity.ModifiedBy = userId;
            entity.ModifiedDate = DateTime.UtcNow;

            return entity;
        }


        // ==========================================
        // GET EDITABLE DRAFT
        // ==========================================

        private async Task<PackagingMaster> GetEditableDraftAsync(
            int id,
            int vendorId)
        {
            var entity =
                await _unitOfWork.PackagingMaster
                    .GetWithDetailsAsync(id, vendorId);

            if (entity == null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid packaging document.");
            }

            if (entity.Status != "Draft")
            {
                throw new ArgumentException(
                    "Only draft documents can be updated.");
            }

            return entity;
        }


        // ==========================================
        // GET BY ID
        // ==========================================

        public async Task<PackagingEntryVm?> GetByIdAsync(
            int id,
            int vendorId)
        {
            var entity =
                await _unitOfWork.PackagingMaster
                    .GetWithDetailsAsync(id, vendorId);

            if (entity == null)
                return null;

            return _mapper.Map<PackagingEntryVm>(entity);
        }


        // ==========================================
        // GET DRAFTS
        // ==========================================

        public async Task<List<PackagingDraftVm>> GetDraftsAsync(
            int vendorId)
        {
            var entities =
                await _unitOfWork.PackagingMaster
                    .GetDraftsByVendorAsync(vendorId);

            return _mapper.Map<List<PackagingDraftVm>>(entities);
        }


        // ==========================================
        // UPDATE BASIC SECTIONS
        // ==========================================

        private void UpdateBasicSections(
            PackagingEntryDto dto,
            PackagingMaster entity,
            string userId)
        {
            var now = DateTime.UtcNow;

            if (dto.VendorInformation != null)
            {
                if (entity.VendorInformation == null)
                {
                    entity.VendorInformation =
                        _mapper.Map<VendorInformation>(
                            dto.VendorInformation);

                    entity.VendorInformation.CreatedBy = userId;
                    entity.VendorInformation.CreatedDate = now;
                }
                else
                {
                    _mapper.Map(
                        dto.VendorInformation,
                        entity.VendorInformation);

                    entity.VendorInformation.ModifiedBy = userId;
                    entity.VendorInformation.ModifiedDate = now;
                }
            }

            if (dto.PrimaryPackaging != null)
            {
                if (entity.PrimaryPackaging == null)
                {
                    entity.PrimaryPackaging =
                        _mapper.Map<PrimaryPackaging>(
                            dto.PrimaryPackaging);

                    entity.PrimaryPackaging.CreatedBy = userId;
                    entity.PrimaryPackaging.CreatedDate = now;
                }
                else
                {
                    _mapper.Map(
                        dto.PrimaryPackaging,
                        entity.PrimaryPackaging);

                    entity.PrimaryPackaging.ModifiedBy = userId;
                    entity.PrimaryPackaging.ModifiedDate = now;
                }
            }

            if (dto.SecondaryPackaging != null)
            {
                if (entity.SecondaryPackaging == null)
                {
                    entity.SecondaryPackaging =
                        _mapper.Map<SecondaryPackaging>(
                            dto.SecondaryPackaging);

                    entity.SecondaryPackaging.CreatedBy = userId;
                    entity.SecondaryPackaging.CreatedDate = now;
                }
                else
                {
                    _mapper.Map(
                        dto.SecondaryPackaging,
                        entity.SecondaryPackaging);

                    entity.SecondaryPackaging.ModifiedBy = userId;
                    entity.SecondaryPackaging.ModifiedDate = now;
                }
            }
        }


        // ==========================================
        // UPDATE OPTIONAL SECTIONS
        // ==========================================

        private void UpdateOptionalSections(
            PackagingEntryDto dto,
            PackagingMaster entity,
            string userId,
            DraftImageChanges changes)
        {
            var now = DateTime.UtcNow;

            entity.IsTertiary = dto.IsTertiary;

            if (!dto.IsTertiary)
            {
                if (entity.TertiaryPackaging != null)
                {
                    RemoveDraftSectionImages(
                        entity.TertiaryPackaging.Images,
                        changes);

                    _unitOfWork.PackagingMaster
                        .DeleteTertiaryPackaging(
                            entity.TertiaryPackaging);

                    entity.TertiaryPackaging = null;
                }
            }
            else if (dto.TertiaryPackaging != null)
            {
                if (entity.TertiaryPackaging == null)
                {
                    entity.TertiaryPackaging =
                        _mapper.Map<TertiaryPackaging>(
                            dto.TertiaryPackaging);

                    entity.TertiaryPackaging.CreatedBy = userId;
                    entity.TertiaryPackaging.CreatedDate = now;
                }
                else
                {
                    _mapper.Map(
                        dto.TertiaryPackaging,
                        entity.TertiaryPackaging);

                    entity.TertiaryPackaging.ModifiedBy = userId;
                    entity.TertiaryPackaging.ModifiedDate = now;
                }
            }

            if (dto.Additional11Packaging == null)
            {
                if (entity.Additional11Packaging != null)
                {
                    RemoveDraftSectionImages(
                        entity.Additional11Packaging.Images,
                        changes);

                    _unitOfWork.PackagingMaster
                        .DeleteAdditional11Packaging(
                            entity.Additional11Packaging);

                    entity.Additional11Packaging = null;
                }
            }
            else
            {
                if (entity.Additional11Packaging == null)
                {
                    entity.Additional11Packaging =
                        _mapper.Map<Additional11Packaging>(
                            dto.Additional11Packaging);

                    entity.Additional11Packaging.CreatedBy = userId;
                    entity.Additional11Packaging.CreatedDate = now;
                }
                else
                {
                    _mapper.Map(
                        dto.Additional11Packaging,
                        entity.Additional11Packaging);

                    entity.Additional11Packaging.ModifiedBy = userId;
                    entity.Additional11Packaging.ModifiedDate = now;
                }
            }
        }


        // ==========================================
        // UPDATE ADDITIONAL PACKAGINGS
        // ==========================================

        private void UpdateAdditionalPackagings(
            PackagingEntryDto dto,
            PackagingMaster entity,
            string userId,
            DraftImageChanges changes)
        {
            var now = DateTime.UtcNow;

            var normalTypes = GetNormalTypes();

            var selectedItems = dto.AdditionalPackagings
                .Where(x => x.IsSelected)
                .ToList();

            if (selectedItems.Any(
                x => !normalTypes.ContainsKey(x.ValueId)))
            {
                throw new ArgumentException(
                    "Invalid additional packaging type.");
            }

            if (selectedItems.GroupBy(x => x.ValueId)
                .Any(g => g.Count() > 1))
            {
                throw new ArgumentException(
                    "Duplicate additional packaging type.");
            }

            var selectedIds = selectedItems
                .Select(x => x.ValueId)
                .ToHashSet();

            if (dto.IsOtherSelected)
            {
                selectedIds.Add(12);
            }

            var removedItems = entity.AdditionalPackagings
                .Where(x => !selectedIds.Contains(x.ValueId))
                .ToList();

            foreach (var item in removedItems)
            {
                RemoveDraftSectionImages(
                    item.Images, changes);

                _unitOfWork.PackagingMaster
                    .DeleteAdditionalPackaging(item);

                entity.AdditionalPackagings.Remove(item);
            }

            foreach (var item in selectedItems)
            {
                var existing = entity.AdditionalPackagings
                    .FirstOrDefault(x => x.ValueId == item.ValueId);

                if (existing == null)
                {
                    var newItem =
                        _mapper.Map<AdditionalPackaging>(item);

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

            if (dto.IsOtherSelected)
            {
                var othersDto =
                    dto.OthersPackaging ??
                    new OthersPackagingDto();

                var existing = entity.AdditionalPackagings
                    .FirstOrDefault(x => x.ValueId == 12);

                if (existing == null)
                {
                    var newItem =
                        _mapper.Map<AdditionalPackaging>(
                            othersDto);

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


        // ==========================================
        // VALID ADDITIONAL PACKAGING TYPES
        // ==========================================

        private Dictionary<int, string> GetNormalTypes()
        {
            return new Dictionary<int, string>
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
        }


        // ==========================================
        // PREPARE ALL IMAGE SECTIONS
        // ==========================================

        private List<(
            string SectionKey,
            List<PackagingImageDto> Images,
            ICollection<PackagingImage> Destination)>
            PrepareImageSections(
                PackagingEntryDto dto,
                PackagingMaster entity,
                bool isFinal)
        {
            var sections = new List<(
                string SectionKey,
                List<PackagingImageDto> Images,
                ICollection<PackagingImage> Destination)>();

            var usedTokens = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            void Register(
                IEnumerable<PackagingImageDto>? images,
                ICollection<PackagingImage> destination,
                string sectionKey,
                string? eprCompliance,
                byte normalPhotoCount)
            {
                var validated = ValidateSectionImages(
                    images,
                    destination,
                    sectionKey,
                    eprCompliance,
                    normalPhotoCount,
                    isFinal);

                foreach (var image in validated)
                {
                    if (!string.IsNullOrWhiteSpace(image.UploadToken) &&
                        !usedTokens.Add(image.UploadToken))
                    {
                        throw new ArgumentException(
                            "Duplicate image upload token.");
                    }
                }

                sections.Add(
                    (sectionKey, validated, destination));
            }

            if (isFinal &&
                (dto.VendorInformation == null ||
                 entity.VendorInformation == null))
            {
                throw new ArgumentException(
                    "Vendor Information is required.");
            }

            // Primary Packaging

            if (dto.PrimaryPackaging != null &&
                entity.PrimaryPackaging != null)
            {
                Register(
                    dto.PrimaryPackaging.Images,
                    entity.PrimaryPackaging.Images,
                    "Primary",
                    dto.PrimaryPackaging.EprCompliance,
                    2);
            }
            else if (isFinal)
            {
                throw new ArgumentException(
                    "Primary Packaging is required.");
            }

            // Secondary Packaging

            if (dto.SecondaryPackaging != null &&
                entity.SecondaryPackaging != null)
            {
                Register(
                    dto.SecondaryPackaging.Images,
                    entity.SecondaryPackaging.Images,
                    "Secondary",
                    dto.SecondaryPackaging.EprCompliance,
                    2);
            }
            else if (isFinal)
            {
                throw new ArgumentException(
                    "Secondary Packaging is required.");
            }

            // Tertiary Packaging

            if (dto.IsTertiary)
            {
                if (dto.TertiaryPackaging != null &&
                    entity.TertiaryPackaging != null)
                {
                    Register(
                        dto.TertiaryPackaging.Images,
                        entity.TertiaryPackaging.Images,
                        "Tertiary",
                        dto.TertiaryPackaging.EprCompliance,
                        1);
                }
                else if (isFinal)
                {
                    throw new ArgumentException(
                        "Tertiary Packaging is required.");
                }
            }

            // Additional Packaging

            foreach (var item in dto.AdditionalPackagings
                .Where(x => x.IsSelected))
            {
                var additional = entity.AdditionalPackagings
                    .Single(x => x.ValueId == item.ValueId);

                Register(
                    item.Images,
                    additional.Images,
                    $"Additional:{item.ValueId}",
                    item.EprCompliance,
                    1);
            }

            // Corrugated Packaging

            if (dto.Additional11Packaging != null)
            {
                if (entity.Additional11Packaging == null)
                {
                    throw new ArgumentException(
                        "Corrugated Packaging is invalid.");
                }

                Register(
                    dto.Additional11Packaging.Images,
                    entity.Additional11Packaging.Images,
                    "Corrugated",
                    dto.Additional11Packaging.EprCompliance,
                    1);
            }

            // Others Packaging

            if (dto.IsOtherSelected)
            {
                if (dto.OthersPackaging != null)
                {
                    var others = entity.AdditionalPackagings
                        .Single(x => x.ValueId == 12);

                    Register(
                        dto.OthersPackaging.Images,
                        others.Images,
                        "Others",
                        dto.OthersPackaging.EprCompliance,
                        1);
                }
                else if (isFinal)
                {
                    throw new ArgumentException(
                        "Others Packaging is required.");
                }
            }

            return sections;
        }


        // ==========================================
        // VALIDATE IMAGE SECTIONS
        // ==========================================

        private List<PackagingImageDto> ValidateSectionImages(
            IEnumerable<PackagingImageDto>? images,
            ICollection<PackagingImage> destination,
            string sectionKey,
            string? eprCompliance,
            byte normalPhotoCount,
            bool isFinal)
        {
            bool isEprYes = string.Equals(
                eprCompliance,
                "Yes",
                StringComparison.OrdinalIgnoreCase);

            bool isEprNo = string.Equals(
                eprCompliance,
                "No",
                StringComparison.OrdinalIgnoreCase);

            if (isFinal && !isEprYes && !isEprNo)
            {
                throw new ArgumentException(
                    $"{sectionKey}: Please select EPR Compliance.");
            }

            var expected =
                new Dictionary<byte, string>();

            for (byte sequence = 1;
                 sequence <= normalPhotoCount;
                 sequence++)
            {
                expected.Add(sequence, "Packaging");
            }

            if (isEprYes)
            {
                expected.Add(
                    (byte)(normalPhotoCount + 1),
                    "EPR");
            }

            var selected = images?
                .Where(x =>
                    isEprYes || x.ImageType != "EPR")
                .ToList()
                ?? new List<PackagingImageDto>();

            if (selected.GroupBy(x => x.ImageSequence)
                .Any(g => g.Count() > 1))
            {
                throw new ArgumentException(
                    $"{sectionKey}: Duplicate image sequence.");
            }

            foreach (var image in selected)
            {
                if (!expected.TryGetValue(
                    image.ImageSequence, out var expectedType) ||
                    expectedType != image.ImageType)
                {
                    throw new ArgumentException(
                        $"{sectionKey}: Invalid image type or sequence.");
                }

                bool hasExisting =
                    image.ExistingImageId.HasValue;

                bool hasUpload =
                    !string.IsNullOrWhiteSpace(
                        image.UploadToken);

                if (hasExisting == hasUpload)
                {
                    throw new ArgumentException(
                        $"{sectionKey}: Invalid image reference.");
                }

                if (hasExisting &&
                    !destination.Any(x =>
                        x.Id == image.ExistingImageId &&
                        x.ImageType == image.ImageType &&
                        x.ImageSequence == image.ImageSequence))
                {
                    throw new ArgumentException(
                        $"{sectionKey}: Invalid existing image.");
                }
            }

            // Mandatory photos are required only for Final Submit.

            if (isFinal)
            {
                foreach (var item in expected)
                {
                    if (!selected.Any(x =>
                        x.ImageSequence == item.Key &&
                        x.ImageType == item.Value))
                    {
                        throw new ArgumentException(
                            $"{sectionKey}: Required " +
                            $"{item.Value} photo {item.Key} is missing.");
                    }
                }
            }

            return selected;
        }


        // ==========================================
        // SYNC DRAFT / FINAL IMAGES
        // ==========================================

        private async Task SyncSectionImagesAsync(
            List<PackagingImageDto> requested,
            ICollection<PackagingImage> existingImages,
            string sectionKey,
            int vendorId,
            int vendorItemId,
            string userId,
            bool isFinal,
            DraftImageChanges changes)
        {
            var slots = requested
                .Select(x =>
                    (x.ImageType, x.ImageSequence))
                .ToHashSet();

            var removed = existingImages
                .Where(x => !slots.Contains(
                    (x.ImageType, x.ImageSequence)))
                .ToList();

            foreach (var image in removed)
            {
                RemoveImageRecord(
                    existingImages,
                    image,
                    changes);
            }

            foreach (var item in requested)
            {
                if (item.ExistingImageId.HasValue)
                {
                    var existingImage = existingImages
                        .Single(x => x.Id == item.ExistingImageId);

                    if (isFinal)
                    {
                        if (existingImage.ImagePath.StartsWith(
                            "Draft/", StringComparison.Ordinal))
                        {
                            var oldPath =
                                existingImage.ImagePath;

                            var finalPath =
                                await _imageStorageService
                                    .CopyDraftToFinalAsync(oldPath);

                            changes.NewPaths.Add(finalPath);
                            changes.RemovedPaths.Add(oldPath);

                            existingImage.ImagePath = finalPath;
                            existingImage.ModifiedBy = userId;
                            existingImage.ModifiedDate =
                                DateTime.UtcNow;
                        }
                        else if (
                            !existingImage.ImagePath.StartsWith(
                                "Final/", StringComparison.Ordinal) ||
                            await _imageStorageService.GetStoredAsync(
                                existingImage.ImagePath) == null)
                        {
                            throw new ArgumentException(
                                $"{sectionKey}: Saved image file is missing or invalid.");
                        }
                    }

                    continue;
                }

                var uploadToken = item.UploadToken!;

                var saved = isFinal
                    ? await _imageStorageService.SavePermanentAsync(
                        uploadToken,
                        vendorId,
                        userId,
                        vendorItemId,
                        sectionKey,
                        item.ImageType,
                        item.ImageSequence)

                    : await _imageStorageService.SaveDraftAsync(
                        uploadToken,
                        vendorId,
                        userId,
                        vendorItemId,
                        sectionKey,
                        item.ImageType,
                        item.ImageSequence);

                changes.NewPaths.Add(saved.ImagePath);

                changes.UploadTokens.Add(uploadToken);

                var existing = existingImages.FirstOrDefault(x =>
                    x.ImageType == item.ImageType &&
                    x.ImageSequence == item.ImageSequence);

                if (existing == null)
                {
                    existingImages.Add(new PackagingImage
                    {
                        ImageSequence = saved.ImageSequence,
                        ImageType = saved.ImageType,
                        FileName = saved.FileName,
                        ImagePath = saved.ImagePath,
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = userId
                    });
                }
                else
                {
                    changes.RemovedPaths.Add(
                        existing.ImagePath);

                    existing.FileName = saved.FileName;
                    existing.ImagePath = saved.ImagePath;
                    existing.ModifiedBy = userId;
                    existing.ModifiedDate = DateTime.UtcNow;
                }
            }
        }


        // ==========================================
        // REMOVE IMAGE RECORD
        // ==========================================

        private void RemoveImageRecord(
            ICollection<PackagingImage> images,
            PackagingImage image,
            DraftImageChanges changes)
        {
            changes.RemovedPaths.Add(image.ImagePath);

            _unitOfWork.PackagingMaster
                .DeletePackagingImage(image);

            images.Remove(image);
        }


        private void RemoveDraftSectionImages(
            ICollection<PackagingImage> images,
            DraftImageChanges changes)
        {
            foreach (var image in images.ToList())
            {
                RemoveImageRecord(
                    images,
                    image,
                    changes);
            }
        }


        private void TryRemoveStoredImage(string imagePath)
        {
            try
            {
                _imageStorageService.RemoveStored(imagePath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning(
                    $"Stored image cleanup failed: {ex.Message}");
            }
        }


        // ==========================================
        // GET SAVED DRAFT IMAGE
        // ==========================================

        public async Task<TemporaryImageContentVm?> GetDraftImageAsync(int documentId, int imageId, int vendorId)
        {
            var entity =  await _unitOfWork.PackagingMaster.GetWithDetailsAsync(documentId, vendorId);

            if (entity == null || entity.Status != "Draft" && entity.Status != "Submitted")
            {
                return null;
            }

            var images = new List<PackagingImage>();

            if (entity.PrimaryPackaging != null)
            {
                images.AddRange(
                    entity.PrimaryPackaging.Images);
            }

            if (entity.SecondaryPackaging != null)
            {
                images.AddRange(
                    entity.SecondaryPackaging.Images);
            }

            if (entity.TertiaryPackaging != null)
            {
                images.AddRange(
                    entity.TertiaryPackaging.Images);
            }

            if (entity.Additional11Packaging != null)
            {
                images.AddRange(
                    entity.Additional11Packaging.Images);
            }

            foreach (var item in entity.AdditionalPackagings)
            {
                images.AddRange(item.Images);
            }

            var image =
                images.FirstOrDefault(x => x.Id == imageId);

            if (image == null)
                return null;

            return await _imageStorageService
                .GetStoredAsync(image.ImagePath);
        }

        public async Task<List<PackagingSubmittedVm>>GetSubmittedAsync(int vendorId)
        {
            var entities = await _unitOfWork.PackagingMaster
                .GetSubmittedByVendorAsync(vendorId);

            return _mapper.Map<List<PackagingSubmittedVm>>(
                entities);
        }
    }
}