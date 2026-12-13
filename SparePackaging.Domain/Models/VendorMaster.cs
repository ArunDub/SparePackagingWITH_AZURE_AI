using SparePackaging.Domain.Models.Commons;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SparePackaging.Domain.Models
{
    [Table("VendorMaster",Schema ="Packaging" )]
    public  class VendorMaster:BaseModel
    {
        [Key]
        public int? VendorId{ get; set; }
        public string VendorCode { get; set; }
        public string VendorName { get; set; } 
    }
}
