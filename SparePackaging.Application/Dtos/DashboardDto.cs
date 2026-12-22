using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.Dtos
{
    public class DashboardDto
    {
        public int? TotalVendors { get; set; }

        public int TotalVendorItems { get; set; }

        public int? DraftDocuments { get; set; }

        public int? FinalDocuments { get; set; }

        public int? SendBackDocuments { get; set; }
    }
}
