using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Infrastructure.AppdbContext
{
    public class AppDbcontext:IdentityDbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext>options):base(options)
        {                
        }
        public DbSet<VendorMaster> VendorMaster { get; set; }
        public DbSet<VendorItem> VendorItem  { get; set; }
    }
}
