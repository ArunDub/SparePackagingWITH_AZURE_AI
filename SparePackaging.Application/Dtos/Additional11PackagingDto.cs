namespace SparePackaging.Application.Dtos
{    
        public class Additional11PackagingDto
        {
            public decimal? LengthValue { get; set; }
            public decimal? WidthValue { get; set; }
            public decimal? HeightValue { get; set; }
            public decimal? WeightValue { get; set; }

            public decimal? NoOfPly { get; set; }
            public string? NoOfSemiCraft { get; set; }
            public string? NoOfVirginCraft { get; set; }
            public string? FluteCombination { get; set; }

            public decimal? BoxGSM { get; set; }
            public decimal? BurstingStrength { get; set; }
            public decimal? Moisture { get; set; }

            public string? EprCompliance { get; set; }

            public List<PackagingImageDto> Images { get; set; }
                = new List<PackagingImageDto>();
        }
    }
