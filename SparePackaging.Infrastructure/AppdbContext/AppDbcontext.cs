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
        public DbSet<PackagingMaster> PackagingMasters { get; set; }
        public DbSet<VendorInformation> VendorInformations { get; set; }
        public DbSet<PrimaryPackaging> PrimaryPackagings { get; set; }
        public DbSet<SecondaryPackaging> SecondaryPackagings { get; set; }
        public DbSet<TertiaryPackaging> TertiaryPackagings { get; set; }
        public DbSet<AdditionalPackaging> AdditionalPackagings { get; set; }
        public DbSet<Additional11Packaging> Additional11Packagings { get; set; }
        public DbSet<PackagingImage> PackagingImages { get; set; }
        public DbSet<CountryMaster> CountryMasters { get; set; }
        public DbSet<DocumentSequence> DocumentSequences { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("Packaging");

            modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers", "Packaging");

            ///////////////////////////////////////////////////

            modelBuilder.Entity<PackagingMaster>(entity =>
            {
                entity.ToTable("PackagingMaster", "Packaging");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.DocumentId).HasMaxLength(200);

                entity.Property(x => x.Status)
                    .HasMaxLength(20)
                    .IsRequired()
                    .HasDefaultValue("Draft");

                entity.Property(x => x.IsTertiary)
                    .HasDefaultValue(false);

                entity.Property(x => x.CreatedDate).HasDefaultValueSql("SYSUTCDATETIME()");

                entity.Property(x => x.CreatedBy)
                    .HasMaxLength(450);

                entity.Property(x => x.ModifiedBy)
                    .HasMaxLength(450);

                entity.HasOne(x => x.VendorItem)
                    .WithMany()
                    .HasForeignKey(x => x.VendorItemId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            modelBuilder.Entity<VendorInformation>(entity =>
            {
                entity.ToTable("VendorInformation", "Packaging");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.VendorName).HasMaxLength(200);
                entity.Property(x => x.ItemNo).HasMaxLength(100);
                entity.Property(x => x.MobileNo).HasMaxLength(30);
                entity.Property(x => x.Remark).HasMaxLength(1000);
                entity.Property(x => x.ItemFamily).HasMaxLength(200);
                entity.Property(x => x.ContactPerson).HasMaxLength(200);
                entity.Property(x => x.Email).HasMaxLength(200);
                entity.Property(x => x.PlantCode).HasMaxLength(100);
                entity.Property(x => x.SupplierCategory).HasMaxLength(200);

                entity.Property(x => x.CreatedDate)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.Property(x => x.CreatedBy).HasMaxLength(450);
                entity.Property(x => x.ModifiedBy).HasMaxLength(450);

                // One-to-One Relationship
                entity.HasOne(x => x.PackagingMaster)
                    .WithOne(x => x.VendorInformation)
                    .HasForeignKey<VendorInformation>(x => x.PackagingMasterId)
                    .OnDelete(DeleteBehavior.NoAction);

                // One-to-Many Relationship
                entity.HasOne(x => x.CountryMaster)
                    .WithMany()
                    .HasForeignKey(x => x.CountryId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            modelBuilder.Entity<CountryMaster>(entity =>
            {
                entity.ToTable("CountryMaster", "Packaging");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.CountryName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasIndex(x => x.CountryName)
                    .IsUnique();
            });
            modelBuilder.Entity<PrimaryPackaging>(entity =>
            {
                entity.ToTable("PrimaryPackaging", "Packaging");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.LengthValue)
                    .HasPrecision(18, 3);

                entity.Property(x => x.WidthValue)
                    .HasPrecision(18, 3);

                entity.Property(x => x.HeightValue)
                    .HasPrecision(18, 3);

                entity.Property(x => x.GSM)
                    .HasPrecision(18, 3);

                entity.Property(x => x.CreatedDate)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasOne(x => x.PackagingMaster)
                    .WithOne(x => x.PrimaryPackaging)
                    .HasForeignKey<PrimaryPackaging>(x => x.PackagingMasterId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            modelBuilder.Entity<SecondaryPackaging>(entity =>
            {
                entity.ToTable("SecondaryPackaging", "Packaging");

                entity.HasKey(x => x.Id);

                // Dimensions and weight
                entity.Property(x => x.LengthValue).HasPrecision(18, 3);
                entity.Property(x => x.WidthValue).HasPrecision(18, 3);
                entity.Property(x => x.HeightValue).HasPrecision(18, 3);
                entity.Property(x => x.WeightValue).HasPrecision(18, 3);

                // Carton related fields
                entity.Property(x => x.NoOfPly).HasPrecision(12, 3);
                entity.Property(x => x.NoOfSemiCraft).HasMaxLength(100);
                entity.Property(x => x.NoOfVirginCraft).HasMaxLength(100);
                entity.Property(x => x.FluteCombination).HasMaxLength(100);
                entity.Property(x => x.BoxGSM).HasPrecision(12, 3);
                entity.Property(x => x.BurstingStrength).HasPrecision(12, 3);
                entity.Property(x => x.Moisture).HasPrecision(12, 3);

                // Compliance
                entity.Property(x => x.EprCompliance).HasMaxLength(100);
                entity.Property(x => x.PrintingAsPerNorm).HasMaxLength(200);

                // Audit
                entity.Property(x => x.CreatedDate)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                // Relationship
                entity.HasOne(x => x.PackagingMaster)
                    .WithOne(x => x.SecondaryPackaging)
                    .HasForeignKey<SecondaryPackaging>(x => x.PackagingMasterId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            modelBuilder.Entity<TertiaryPackaging>(entity =>
            {
                entity.ToTable("TertiaryPackaging", "Packaging");

                entity.HasKey(x => x.Id);

                // Dimensions and weight
                entity.Property(x => x.LengthValue).HasPrecision(18, 3);
                entity.Property(x => x.WidthValue).HasPrecision(18, 3);
                entity.Property(x => x.HeightValue).HasPrecision(18, 3);
                entity.Property(x => x.WeightValue).HasPrecision(18, 3);

                // Carton related fields
                entity.Property(x => x.NoOfPly).HasPrecision(12, 3);
                entity.Property(x => x.NoOfSemiCraft).HasMaxLength(100);
                entity.Property(x => x.NoOfVirginCraft).HasMaxLength(100);
                entity.Property(x => x.FluteCombination).HasMaxLength(100);
                entity.Property(x => x.BoxGSM).HasPrecision(12, 3);
                entity.Property(x => x.BurstingStrength).HasPrecision(12, 3);
                entity.Property(x => x.Moisture).HasPrecision(12, 3);

                // Compliance
                entity.Property(x => x.EprCompliance).HasMaxLength(100);
                entity.Property(x => x.PrintingAsPerNorm).HasMaxLength(200);

                // Audit
                entity.Property(x => x.CreatedDate)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                // Relationship
                entity.HasOne(x => x.PackagingMaster)
                    .WithOne(x => x.TertiaryPackaging)
                    .HasForeignKey<TertiaryPackaging>(x => x.PackagingMasterId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            modelBuilder.Entity<AdditionalPackaging>(entity =>
            {
                entity.ToTable("AdditionalPackaging", "Packaging");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.LengthValue).HasPrecision(18, 3);
                entity.Property(x => x.WidthValue).HasPrecision(18, 3);
                entity.Property(x => x.HeightValue).HasPrecision(18, 3);
                entity.Property(x => x.ThicknessValue).HasPrecision(18, 3);
                entity.Property(x => x.WeightValue).HasPrecision(18, 3);

                entity.Property(x => x.NoOfPly).HasPrecision(18, 3);
                entity.Property(x => x.BoxGSM).HasPrecision(18, 3);
                entity.Property(x => x.BurstingStrength).HasPrecision(18, 3);
                entity.Property(x => x.Moisture).HasPrecision(18, 3);

                entity.Property(x => x.NoOfSemiCraft).HasMaxLength(100);
                entity.Property(x => x.NoOfVirginCraft).HasMaxLength(100);
                entity.Property(x => x.FluteCombination).HasMaxLength(200);
                entity.Property(x => x.EprCompliance).HasMaxLength(10);
                entity.Property(x => x.ValueName).HasMaxLength(200);

                entity.Property(x => x.IsSelected)
                    .HasDefaultValue(true);

                entity.Property(x => x.CreatedDate)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasOne(x => x.PackagingMaster)
                    .WithMany(x => x.AdditionalPackagings)
                    .HasForeignKey(x => x.PackagingMasterId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(x => new
                {
                    x.PackagingMasterId,
                    x.ValueId
                }).IsUnique();
            });

            modelBuilder.Entity<Additional11Packaging>(entity =>
            {
                entity.ToTable("Additional11Packaging", "Packaging");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.LengthValue).HasPrecision(18, 3);
                entity.Property(x => x.WidthValue).HasPrecision(18, 3);
                entity.Property(x => x.HeightValue).HasPrecision(18, 3);
                entity.Property(x => x.WeightValue).HasPrecision(18, 3);

                entity.Property(x => x.NoOfPly).HasPrecision(18, 3);
                entity.Property(x => x.BoxGSM).HasPrecision(18, 3);
                entity.Property(x => x.BurstingStrength).HasPrecision(18, 3);
                entity.Property(x => x.Moisture).HasPrecision(18, 3);

                entity.Property(x => x.NoOfSemiCraft).HasMaxLength(100);
                entity.Property(x => x.NoOfVirginCraft).HasMaxLength(100);
                entity.Property(x => x.FluteCombination).HasMaxLength(200);
                entity.Property(x => x.EprCompliance).HasMaxLength(10);

                entity.Property(x => x.CreatedDate)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasOne(x => x.PackagingMaster)
                    .WithOne(x => x.Additional11Packaging)
                    .HasForeignKey<Additional11Packaging>(
                        x => x.PackagingMasterId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            modelBuilder.Entity<PackagingImage>(entity =>
            {
                entity.ToTable("PackagingImages", "Packaging");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.FileName)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(x => x.ImagePath)
                    .HasMaxLength(1000)
                    .IsRequired();

                entity.Property(x => x.CreatedDate)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                // Primary Packaging
                entity.HasOne(x => x.PrimaryPackaging)
                    .WithMany(x => x.Images)
                    .HasForeignKey(x => x.PrimaryPackagingId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Secondary Packaging
                entity.HasOne(x => x.SecondaryPackaging)
                    .WithMany(x => x.Images)
                    .HasForeignKey(x => x.SecondaryPackagingId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Tertiary Packaging
                entity.HasOne(x => x.TertiaryPackaging)
                    .WithMany(x => x.Images)
                    .HasForeignKey(x => x.TertiaryPackagingId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Additional Packaging
                entity.HasOne(x => x.AdditionalPackaging)
                    .WithMany(x => x.Images)
                    .HasForeignKey(x => x.AdditionalPackagingId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Additional11 Packaging
                entity.HasOne(x => x.Additional11Packaging)
                    .WithMany(x => x.Images)
                    .HasForeignKey(x => x.Additional11PackagingId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<DocumentSequence>(entity =>
            {
                entity.ToTable("DocumentSequence", "Packaging");

                entity.HasKey(e => e.VendorItemId);

                entity.Property(e => e.VendorItemId)
                      .ValueGeneratedNever();

                entity.Property(e => e.LastSequence)
                      .IsRequired();
            });
            ///////////////////////////////////////////////////
        }
    }
}

