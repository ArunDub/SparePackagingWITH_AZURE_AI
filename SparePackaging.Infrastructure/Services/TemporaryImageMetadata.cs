namespace SparePackaging.Infrastructure.Services
{
    public class TemporaryImageMetadata
    {
        public string UploadToken { get; set; } = null!;

        public int VendorId { get; set; }

        public string UserId { get; set; } = null!;

        public int VendorItemId { get; set; }

        public string SectionKey { get; set; } = null!;

        public string ImageType { get; set; } = null!;

        public string FileName { get; set; } = null!;

        public string StoredFileName { get; set; } = null!;

        public DateTime ExpiresAtUtc { get; set; }
        public int ImageSequence { get; set; }
    }
}