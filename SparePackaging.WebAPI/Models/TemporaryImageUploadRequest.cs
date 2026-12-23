using Microsoft.AspNetCore.Http;

namespace SparePackaging.WebAPI.Models
{
    public class TemporaryImageUploadRequest
    {
        public IFormFile? File { get; set; }

        public int VendorItemId { get; set; }

        public string SectionKey { get; set; } = null!;

        public string ImageType { get; set; } = "Packaging";
        public int ImageSequence { get; set; }
    }
}