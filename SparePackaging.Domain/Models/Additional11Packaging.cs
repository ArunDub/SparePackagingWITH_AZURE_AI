
    namespace SparePackaging.Domain.Models
    {
        public class Additional11Packaging
        {
            public int Id { get; set; }
            public int PackagingMasterId { get; set; }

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

            public DateTime CreatedDate { get; set; }
            public string? CreatedBy { get; set; }

            public DateTime? ModifiedDate { get; set; }
            public string? ModifiedBy { get; set; }

            // Navigation Properties
            public virtual PackagingMaster PackagingMaster { get; set; } = null!;

            public virtual ICollection<PackagingImage> Images
            {
                get; set;
            } = new List<PackagingImage>();
        }
    }
