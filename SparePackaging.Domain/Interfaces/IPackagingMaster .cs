using SparePackaging.Domain.Models;

namespace SparePackaging.Domain.Interfaces
{
    public interface IPackagingMaster
        : IRepository<PackagingMaster>
    {
        Task<PackagingMaster?> GetWithDetailsAsync(
            int id,
            int vendorId);

        void DeleteTertiaryPackaging(
            TertiaryPackaging entity);

        void DeleteAdditional11Packaging(
            Additional11Packaging entity);

        void DeleteAdditionalPackaging(
            AdditionalPackaging entity);

        Task<List<PackagingMaster>> GetDraftsByVendorAsync(
            int vendorId);

        Task<bool> DraftExistsAsync(
            int vendorItemId);

        Task<List<PackagingMaster>> GetDocumentsByVendorAsync(
            int vendorId);


        // Generate next document sequence

        Task<(string VendorCode, string ItemCode, long Sequence)>
            GetNextDocumentSequenceAsync(
                int vendorItemId,
                int vendorId);

        void DeletePackagingImage(PackagingImage image);

        Task<List<PackagingMaster>> GetSubmittedByVendorAsync(int vendorId);
    }
}