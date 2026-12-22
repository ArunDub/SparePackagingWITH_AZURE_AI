using Microsoft.EntityFrameworkCore;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using SparePackaging.Infrastructure.AppdbContext;

namespace SparePackaging.Infrastructure.Repositories
{
    public class PackagingMasterRepository: Repository<PackagingMaster>, IPackagingMaster
    {

        public PackagingMasterRepository(AppDbcontext context) : base(context)
        {
        }

        public async Task<PackagingMaster?> GetWithDetailsAsync(int id, int vendorId)
        {
            return await _context.PackagingMasters.AsTracking()

                .Include(x => x.VendorItem) .ThenInclude(x => x.VendorMaster)

                .Include(x => x.VendorInformation).ThenInclude(x => x!.CountryMaster)

                .Include(x => x.PrimaryPackaging).ThenInclude(x => x!.Images)

                .Include(x => x.SecondaryPackaging).ThenInclude(x => x!.Images)

                .Include(x => x.TertiaryPackaging).ThenInclude(x => x!.Images)

                .Include(x => x.AdditionalPackagings).ThenInclude(x => x.Images)

                .Include(x => x.Additional11Packaging).ThenInclude(x => x!.Images)

                .AsSplitQuery()

                .FirstOrDefaultAsync(x => x.Id == id && x.VendorItem.VendorId == vendorId);
        }
        public void DeleteTertiaryPackaging(TertiaryPackaging entity)
        {
            _context.Set<TertiaryPackaging>().Remove(entity);
        }

        public void DeleteAdditional11Packaging(Additional11Packaging entity)
        {
            _context.Set<Additional11Packaging>().Remove(entity);
        }
        public void DeleteAdditionalPackaging(AdditionalPackaging entity)
        {
            _context.Set<AdditionalPackaging>().Remove(entity);
        }
        public async Task<List<PackagingMaster>> GetDraftsByVendorAsync(int vendorId)
        {
            return await _context.PackagingMasters.AsNoTracking()
                .Include(x => x.VendorItem)
                    .ThenInclude(x => x.VendorMaster)
                .Where(x => x.VendorItem.VendorId == vendorId &&
                            x.Status == "Draft")
                .OrderByDescending(x => x.ModifiedDate ?? x.CreatedDate)
                .ToListAsync();
        }
        public async Task<bool> DraftExistsAsync(int vendorItemId)
        {
            return await _context.PackagingMasters
                .AnyAsync(x => x.VendorItemId == vendorItemId &&
                               x.Status == "Draft");
        }
        public async Task<List<PackagingMaster>> GetDocumentsByVendorAsync(int vendorId)
        {
            return await _context.PackagingMasters.AsNoTracking()
                .Where(x => x.VendorItem.VendorId == vendorId)
                .OrderByDescending(x => x.ModifiedDate ?? x.CreatedDate)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }
    }
}