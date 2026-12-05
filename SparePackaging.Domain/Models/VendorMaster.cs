using SparePackaging.Domain.Models.Commons;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Domain.Models
{
    public  class VendorMaster:BaseModel
    {
        public int VendorId{ get; set; }
        public string?  VendorCode { get; set; }
        public string? VendorName { get; set; } 
    }
}
