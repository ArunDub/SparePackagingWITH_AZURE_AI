using SparePackaging.Domain.Models.Commons;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Domain.Models
{
    public class VendorItem:BaseModel
    {
        public int Id{ get; set; }
        public int VendorId { get; set; }
        public string ItemCode { get; set; } = null!;
        public string SaleUnit { get; set; } = null!;
        public string ItemDescription { get; set; } = null!;


    }
}
