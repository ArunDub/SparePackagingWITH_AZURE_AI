using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Domain.Models.Commons
{
    public abstract class BaseModel
    {
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public string? IP { get; set; }
    }
}
