namespace SparePackaging.Application.Dtos
{
    public class AdditionalPackagingDto
    {
        public int ValueId { get; set; }
        public string? ValueName { get; set; }

        public decimal? LengthValue { get; set; }
        public decimal? WidthValue { get; set; }
        public decimal? ThicknessValue { get; set; }
        public decimal? WeightValue { get; set; }

        public string? EprCompliance { get; set; }

        public bool IsSelected { get; set; } = true;

        public List<PackagingImageDto> Images { get; set; }
            = new List<PackagingImageDto>();
    }
}