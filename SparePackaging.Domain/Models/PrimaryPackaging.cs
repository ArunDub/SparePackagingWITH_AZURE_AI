namespace SparePackaging.Domain.Models 
{
    public class PrimaryPackaging
    {
        public int Id { get; set; }
        public int PackagingMasterId { get; set; }

        public string? PackagingType { get; set; }
        public decimal? LengthValue { get; set; }
        public decimal? WidthValue { get; set; }
        public decimal? HeightValue { get; set; }
        public decimal? GSM { get; set; }
        public string? Material { get; set; }
        public string? Grade { get; set; }
        public string? Ply { get; set; }
        public string? PackingMethod { get; set; }
        public string? EprCompliance { get; set; }

        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }

        // Navigation Property
        public virtual PackagingMaster PackagingMaster { get; set; } = null!;
        public virtual ICollection<PackagingImage> Images
        {
            get; set;
        } = new List<PackagingImage>();
    }
}