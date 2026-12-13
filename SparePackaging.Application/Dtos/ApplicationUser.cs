using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SparePackaging.Application.Dtos
{
    public class ApplicationUser:IdentityUser 
    {
        public int VendorId { get; set; }
        public string FullName { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
