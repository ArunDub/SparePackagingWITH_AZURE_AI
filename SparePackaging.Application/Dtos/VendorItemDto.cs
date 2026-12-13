using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SparePackaging.Application.Dtos
{
    public  class VendorItemDto: BaseModelDto
    {
        [Key]
        public int Id { get; set; }
        public int VendorId { get; set; }
        public string ItemCode { get; set; } = null!;
        public string SaleUnit { get; set; } = null!;
        public string ItemDescription { get; set; } = null!;
        public bool  IsTertiary { get; set; }
    }
}
