namespace SparePackaging.Domain.Models 
{
    public class VendorInformation
    {
        public int Id { get; set; }
        public int PackagingMasterId { get; set; }

        public string VendorName { get; set; }
        public string ItemNo { get; set; }
        public string MobileNo { get; set; }
        public int? CountryId { get; set; }
        public string Remark { get; set; }
        public string ItemFamily { get; set; }
        public string ContactPerson { get; set; }
        public string Email { get; set; }
        public string PlantCode { get; set; }
        public string SupplierCategory { get; set; }

        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }

        // Navigation Property
        public virtual PackagingMaster PackagingMaster { get; set; } = null!;
        public virtual CountryMaster CountryMaster { get; set; }
    }
}