using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.ViewModels
{
    public class VendorItemVm:BaseModelVm
    {
        public int Id { get; set; }
        public string VendorId { get; set; }
        public string ItemCode { get; set; } = null!;
        public string SaleUnit { get; set; } = null!;
        public string ItemDescription { get; set; } = null!;
        public bool IsTertiary { get; set; }

    }
}
