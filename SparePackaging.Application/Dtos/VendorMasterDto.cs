using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SparePackaging.Application.Dtos
{
    public class VendorMasterDto:BaseModelDto
    {    
        public int VendorId { get; set; }
        public string VendorCode { get; set; }
        public string VendorName { get; set; }
    }
}
