namespace SparePackaging.Domain.Models
{
    public class PackagingMaster
    {
        public int Id { get; set; }
        public int VendorItemId { get; set; }
        public string DocumentId { get; set; }
        public bool IsTertiary { get; set; }

        public string Status { get; set; } = "Draft";

        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }

        // Navigation Property
        public virtual VendorItem VendorItem { get; set; } = null!;
        public virtual VendorInformation VendorInformation { get; set; }
        public virtual PrimaryPackaging PrimaryPackaging { get; set; }
        public virtual SecondaryPackaging SecondaryPackaging { get; set; }
        public virtual TertiaryPackaging TertiaryPackaging { get; set; }
        public virtual Additional11Packaging? Additional11Packaging { get; set; }
        public virtual ICollection<AdditionalPackaging> AdditionalPackagings
        {
            get; set;
        } = new List<AdditionalPackaging>();

    }
}