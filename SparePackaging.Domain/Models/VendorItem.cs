using SparePackaging.Domain.Models.Commons;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SparePackaging.Domain.Models
{
    [Table("VendorItems", Schema = "Packaging")]
    public class VendorItem:BaseModel
    {       
        public int Id{ get; set; }
        public int VendorId { get; set; }
        public string ItemCode { get; set; } = null!;
        public string SaleUnit { get; set; } = null!;
        public string ItemDescription { get; set; } = null!;
        [ForeignKey(nameof(VendorId))]
        public virtual VendorMaster VendorMaster { get; set; }
        public bool IsTertiary { get; set; }


    }
}
