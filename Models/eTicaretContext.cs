using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace eTicaret.Models;

public partial class eTicaretContext : DbContext
{
    public eTicaretContext()
    {
    }

    public eTicaretContext(DbContextOptions<eTicaretContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Kategori> Kategoris { get; set; }

    public virtual DbSet<Kullanici> Kullanicis { get; set; }

    public virtual DbSet<Urunler> Urunlers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=eTicaret;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kategori>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kategori__3214EC27B05F7601");

            entity.ToTable("Kategori");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.KategoriAdi).HasMaxLength(200);
        });

        modelBuilder.Entity<Kullanici>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kullanic__3214EC279F0BF96A");

            entity.ToTable("Kullanici");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.KullaniciAdi).HasMaxLength(500);
            entity.Property(e => e.Sifre).HasMaxLength(500);
        });

        modelBuilder.Entity<Urunler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Urunler__3214EC2738FD3248");

            entity.ToTable("Urunler");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Fiyat).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.KategoriId).HasColumnName("KategoriID");
            entity.Property(e => e.UrunAdi).HasMaxLength(200);

            entity.HasOne(d => d.Kategori).WithMany(p => p.Urunlers)
                .HasForeignKey(d => d.KategoriId)
                .HasConstraintName("FK__Urunler__Kategor__38996AB5");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
