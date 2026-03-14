using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationAssetManagement.Models;

public partial class AssetmanagementContext : DbContext
{
    public AssetmanagementContext()
    {
    }

    public AssetmanagementContext(DbContextOptions<AssetmanagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AssetDefinition> AssetDefinitions { get; set; }

    public virtual DbSet<AssetType> AssetTypes { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Vendor> Vendors { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=CHANDHANA\\SQLEXPRESS;Initial Catalog=ASSETMANAGEMENT;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssetDefinition>(entity =>
        {
            entity.HasKey(e => e.AssetDefinitionId).HasName("PK__AssetDef__02A2EFC5D5DB9BFB");

            entity.ToTable("AssetDefinition");

            entity.Property(e => e.AssetName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.AssetType).WithMany(p => p.AssetDefinitions)
                .HasForeignKey(d => d.AssetTypeId)
                .HasConstraintName("FK_AssetID1");
        });

        modelBuilder.Entity<AssetType>(entity =>
        {
            entity.HasKey(e => e.AssetTypeId).HasName("PK__AssetTyp__FD33C2C2EBBBC93B");

            entity.ToTable("AssetType");

            entity.Property(e => e.AssetTypeId).ValueGeneratedNever();
            entity.Property(e => e.AssetTypeName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Login__3213E83F333631BE");

            entity.ToTable("Login");

            entity.HasIndex(e => e.Username, "UQ__Login__536C85E43AF62E9C").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UserType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.Poid).HasName("PK__Purchase__5F02A2D4BAAF17CE");

            entity.ToTable("PurchaseOrder");

            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.PoOrderNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PO_Order_No");
            entity.Property(e => e.PurchaseDate).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.AssetDefinition).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.AssetDefinitionId)
                .HasConstraintName("FK_AssetDefinitionId");

            entity.HasOne(d => d.AssetType).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.AssetTypeId)
                .HasConstraintName("FK_AssetTypeId");

            entity.HasOne(d => d.Vendor).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.VendorId)
                .HasConstraintName("FK_VendorId");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CCCEDF2D5");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4A499DB74").IsUnique();

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.HasKey(e => e.VendorId).HasName("PK__Vendor__FC8618F3086D66AC");

            entity.ToTable("Vendor");

            entity.Property(e => e.VendorAddress)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.VendorName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.VendorType)
                .HasMaxLength(40)
                .IsUnicode(false);

            entity.HasOne(d => d.AssetType).WithMany(p => p.Vendors)
                .HasForeignKey(d => d.AssetTypeId)
                .HasConstraintName("FK_AssetID2");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
