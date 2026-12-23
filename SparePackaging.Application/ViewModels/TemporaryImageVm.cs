namespace SparePackaging.Application.ViewModels
{
    public class TemporaryImageVm
    {
        public string UploadToken { get; set; } = null!;

        public string FileName { get; set; } = null!;

        public string ImageType { get; set; } = null!;

        public DateTime ExpiresAtUtc { get; set; }
        public int ImageSequence { get; set; }
    }
}