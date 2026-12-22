using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.ViewModels
{
    public class VendorItemVm:BaseModelVm
    {
        public int Id { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; } = null!;
        public string ItemCode { get; set; } = null!;
        public string SaleUnit { get; set; } = null!;
        public string ItemDescription { get; set; } = null!;
        public bool IsTertiary { get; set; }
        public string? DocumentId { get; set; }

        public string? PackagingStatus { get; set; }

        public int? DraftId { get; set; }

        public int? FinalPackagingId { get; set; }

    }
}
