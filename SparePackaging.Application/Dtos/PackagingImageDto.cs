namespace SparePackaging.Application.Dtos
{
    public class PackagingImageDto
    {
        public byte ImageSequence { get; set; }

        public string ImageType { get; set; } = "Packaging";

        public string? UploadToken { get; set; }

        public int? ExistingImageId { get; set; }
    }
}