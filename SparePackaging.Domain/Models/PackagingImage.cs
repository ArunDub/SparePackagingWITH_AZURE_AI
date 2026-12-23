namespace SparePackaging.Domain.Models
{
    public class PackagingImage
    {
        public int Id { get; set; }

        public int? PrimaryPackagingId { get; set; }
        public int? SecondaryPackagingId { get; set; }
        public int? TertiaryPackagingId { get; set; }
        public int? AdditionalPackagingId { get; set; }
        public int? Additional11PackagingId { get; set; }

        public byte ImageSequence { get; set; }

        public string ImageType { get; set; } = "Packaging";

        public string FileName { get; set; } = null!;

        public string ImagePath { get; set; } = null!;

        public DateTime CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string? ModifiedBy { get; set; }

        // Navigation Properties

        public virtual PrimaryPackaging? PrimaryPackaging { get; set; }

        public virtual SecondaryPackaging? SecondaryPackaging { get; set; }

        public virtual TertiaryPackaging? TertiaryPackaging { get; set; }

        public virtual AdditionalPackaging? AdditionalPackaging { get; set; }

        public virtual Additional11Packaging? Additional11Packaging { get; set; }

    }
}