using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.ViewModels
{
    public class VendorMasterVm:BaseModelVm
    {
        public int VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
    }
}
