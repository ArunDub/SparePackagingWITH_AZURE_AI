using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SparePackaging.Application.Dtos;
using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Infrastructure.AppdbContext
{
    public class AppDbcontext:IdentityDbContext<ApplicationUser>
    {
        public AppDbcontext(DbContextOptions<AppDbcontext>options):base(options)
        {                
        }
        public DbSet<VendorMaster> VendorMaster { get; set; }
        public DbSet<VendorItem> VendorItems  { get; set; } 
        public DbSet<RefreshToken> RefreshToken { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("Packaging");

            modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers", "Packaging");
        }
    }
}
