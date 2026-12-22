namespace SparePackaging.Application.ViewModels
{
        public class PackagingDraftVm
        {
            public int Id { get; set; }
            public int VendorItemId { get; set; }
            public string? VendorCode { get; set; }
            public string? ItemCode { get; set; }
            public string? ItemDescription { get; set; }

            public bool IsTertiary { get; set; }
            public string? Status { get; set; }
            public DateTime CreatedDate { get; set; }
            public DateTime? ModifiedDate { get; set; }
        }
    }
