namespace SparePackaging.Application.Dtos
{
    public class PrimaryPackagingDto
    {
        public string  PackagingType { get; set; }
        public decimal  LengthValue { get; set; }
        public decimal  WidthValue { get; set; }
        public decimal  HeightValue { get; set; }
        public decimal  GSM { get; set; }
        public string  Material { get; set; }
        public string  Grade { get; set; }
        public string  Ply { get; set; }
        public string  PackingMethod { get; set; }
        public List<PackagingImageDto> Images { get; set; } = new List<PackagingImageDto>();

        public string? EprCompliance { get; set; }
    }
}