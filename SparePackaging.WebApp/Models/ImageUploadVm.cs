namespace SparePackaging.WebApp.Models
{
    public class ImageUploadVm
    {
        public string SectionKey { get; set; } = null!;

        public string ImageType { get; set; } = "Packaging";

        public string FieldPrefix { get; set; } = null!;

        public string Title { get; set; } = "Packaging Images";

        public int MaxFiles { get; set; } = 12;
        public int? ImageSequence { get; set; }
    }
}