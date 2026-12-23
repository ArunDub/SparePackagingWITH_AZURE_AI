using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using SparePackaging.Infrastructure.AppdbContext;

namespace SparePackaging.Infrastructure.Repositories
{
    public class PackagingMasterRepository
        : Repository<PackagingMaster>, IPackagingMaster
    {
        public PackagingMasterRepository(
            AppDbcontext context) : base(context)
        {
        }


        // ==========================================
        // GET PACKAGING DETAILS
        // ==========================================

        public async Task<PackagingMaster?> GetWithDetailsAsync(
            int id,
            int vendorId)
        {
            return await _context.PackagingMasters
                .AsTracking()

                .Include(x => x.VendorItem)
                    .ThenInclude(x => x.VendorMaster)

                .Include(x => x.VendorInformation)
                    .ThenInclude(x => x!.CountryMaster)

                .Include(x => x.PrimaryPackaging)
                    .ThenInclude(x => x!.Images)

                .Include(x => x.SecondaryPackaging)
                    .ThenInclude(x => x!.Images)

                .Include(x => x.TertiaryPackaging)
                    .ThenInclude(x => x!.Images)

                .Include(x => x.AdditionalPackagings)
                    .ThenInclude(x => x.Images)

                .Include(x => x.Additional11Packaging)
                    .ThenInclude(x => x!.Images)

                .AsSplitQuery()

                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.VendorItem.VendorId == vendorId);
        }


        // ==========================================
        // DELETE TERTIARY PACKAGING
        // ==========================================

        public void DeleteTertiaryPackaging(
            TertiaryPackaging entity)
        {
            _context.Set<TertiaryPackaging>()
                .Remove(entity);
        }


        // ==========================================
        // DELETE CORRUGATED PACKAGING
        // ==========================================

        public void DeleteAdditional11Packaging(
            Additional11Packaging entity)
        {
            _context.Set<Additional11Packaging>()
                .Remove(entity);
        }


        // ==========================================
        // DELETE ADDITIONAL PACKAGING
        // ==========================================

        public void DeleteAdditionalPackaging(
            AdditionalPackaging entity)
        {
            _context.Set<AdditionalPackaging>()
                .Remove(entity);
        }


        // ==========================================
        // GET DRAFTS BY VENDOR
        // ==========================================

        public async Task<List<PackagingMaster>>GetDraftsByVendorAsync(int vendorId)
        {
            return await _context.PackagingMasters
                .AsNoTracking()

                .Include(x => x.VendorItem)
                    .ThenInclude(x => x.VendorMaster)

                .Where(x =>
                    x.VendorItem.VendorId == vendorId &&
                    x.Status == "Draft")

                .OrderByDescending(x =>
                    x.ModifiedDate ?? x.CreatedDate)

                .ToListAsync();
        }


        // ==========================================
        // CHECK EXISTING DRAFT
        // ==========================================

        public async Task<bool> DraftExistsAsync(
            int vendorItemId)
        {
            return await _context.PackagingMasters
                .AnyAsync(x =>
                    x.VendorItemId == vendorItemId &&
                    x.Status == "Draft");
        }


        // ==========================================
        // GET ALL DOCUMENTS BY VENDOR
        // ==========================================

        public async Task<List<PackagingMaster>>
            GetDocumentsByVendorAsync(int vendorId)
        {
            return await _context.PackagingMasters
                .AsNoTracking()

                .Where(x =>
                    x.VendorItem.VendorId == vendorId)

                .OrderByDescending(x =>
                    x.ModifiedDate ?? x.CreatedDate)

                .ThenByDescending(x => x.Id)

                .ToListAsync();
        }


        // ==========================================
        // GENERATE NEXT DOCUMENT SEQUENCE
        // ==========================================

        public async Task<(
            string VendorCode,
            string ItemCode,
            long Sequence)>
            GetNextDocumentSequenceAsync(
                int vendorItemId,
                int vendorId)
        {
            // 1. Verify vendor item ownership

            var item = await _context.Set<VendorItem>()
                .AsNoTracking()

                .Where(x =>
                    x.Id == vendorItemId &&
                    x.VendorId == vendorId)

                .Select(x => new
                {
                    VendorCode = x.VendorMaster.VendorCode,
                    x.ItemCode
                })

                .FirstOrDefaultAsync();


            if (item == null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid vendor item.");
            }


            if (string.IsNullOrWhiteSpace(item.VendorCode) ||
                string.IsNullOrWhiteSpace(item.ItemCode))
            {
                throw new ArgumentException(
                    "Vendor code or item code is missing.");
            }


            // 2. Create EF execution strategy

            var strategy =
                _context.Database.CreateExecutionStrategy();


            return await strategy.ExecuteAsync(async () =>
            {
                // 3. Begin serializable transaction

                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);


                var sequenceQuery =
                    _context.Set<DocumentSequence>()
                        .Where(x =>
                            x.VendorItemId == vendorItemId);


                // 4. Increment existing sequence

                var affectedRows =
                    await sequenceQuery.ExecuteUpdateAsync(
                        setters => setters.SetProperty(
                            x => x.LastSequence,
                            x => x.LastSequence + 1));


                long nextSequence;


                // 5. First document for this vendor item

                if (affectedRows == 0)
                {
                    nextSequence = 1;

                    await _context.Database
                        .ExecuteSqlAsync($@"
                            INSERT INTO
                                Packaging.DocumentSequence
                            (
                                VendorItemId,
                                LastSequence
                            )
                            VALUES
                            (
                                {vendorItemId},
                                {nextSequence}
                            )");
                }

                // 6. Existing sequence

                else
                {
                    nextSequence = await sequenceQuery
                        .AsNoTracking()
                        .Select(x => x.LastSequence)
                        .SingleAsync();
                }


                // 7. Commit sequence transaction

                await transaction.CommitAsync();


                // 8. Return document generation details

                return (
                    VendorCode: item.VendorCode,
                    ItemCode: item.ItemCode,
                    Sequence: nextSequence
                );
            });
        }
        public void DeletePackagingImage(PackagingImage image)
        {
            _context.Set<PackagingImage>().Remove(image);
        }

        public async Task<List<PackagingMaster>>
    GetSubmittedByVendorAsync(int vendorId)
        {
            return await _context.PackagingMasters
                .AsNoTracking()

                .Include(x => x.VendorItem)
                    .ThenInclude(x => x.VendorMaster)

                .Where(x =>
                    x.VendorItem.VendorId == vendorId &&
                    x.Status == "Submitted")

                .OrderByDescending(x =>
                    x.ModifiedDate ?? x.CreatedDate)

                .ToListAsync();
        }
    }
}