namespace SparePackaging.Infrastructure.Services
{
    public class ImageStorageOptions
    {
        public string RootPath { get; set; } = null!;

        public int MaxFileSizeBytes { get; set; } = 5242880;

        public int TempExpiryHours { get; set; } = 24;
    }
}