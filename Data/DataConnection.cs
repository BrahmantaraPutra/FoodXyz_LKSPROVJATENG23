using System;
using System.Collections.Generic;
using FoodXyz_LKSPROV23JABAR.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodXyz_LKSPROV23JABAR.Data;

public partial class DataConnection : DbContext
{
    public DataConnection()
    {
    }

    public DataConnection(DbContextOptions<DataConnection> options)
        : base(options)
    {
    }

    public virtual DbSet<Barang> Barangs { get; set; }

    public virtual DbSet<Log> Logs { get; set; }

    public virtual DbSet<Transaksi> Transaksis { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=FoodXyz;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Barang>(entity =>
        {
            entity.HasKey(e => e.IdBarang).HasName("PK__Barang__13792DC6FF0DE39C");

            entity.ToTable("Barang");

            entity.Property(e => e.IdBarang).HasColumnName("id_barang");
            entity.Property(e => e.ExpiredDate).HasColumnName("expired_date");
            entity.Property(e => e.HargaSatuan).HasColumnName("harga_satuan");
            entity.Property(e => e.JumlahBarang).HasColumnName("jumlah_barang");
            entity.Property(e => e.KodeBarang)
                .HasMaxLength(50)
                .HasColumnName("kode_barang");
            entity.Property(e => e.NamaBarang)
                .HasMaxLength(50)
                .HasColumnName("nama_barang");
            entity.Property(e => e.Satuan)
                .HasMaxLength(50)
                .HasColumnName("satuan");
        });

        modelBuilder.Entity<Log>(entity =>
        {
            entity.HasKey(e => e.IdLog).HasName("PK__Log__6CC851FE09A3B420");

            entity.ToTable("Log");

            entity.Property(e => e.IdLog).HasColumnName("id_log");
            entity.Property(e => e.Aktivitas)
                .HasMaxLength(50)
                .HasColumnName("aktivitas");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.Waktu)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("waktu");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Logs)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Log_Users");
        });

        modelBuilder.Entity<Transaksi>(entity =>
        {
            entity.HasKey(e => e.IdTransaksi).HasName("PK__Transaks__205B81D065700E6C");

            entity.ToTable("Transaksi");

            entity.Property(e => e.IdTransaksi).HasColumnName("id_transaksi");
            entity.Property(e => e.IdBarang).HasColumnName("id_barang");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.NoTransaksi)
                .HasMaxLength(50)
                .HasColumnName("no_transaksi");
            entity.Property(e => e.TglTransaksi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tgl_transaksi");
            entity.Property(e => e.TotalBayar).HasColumnName("total_bayar");

            entity.HasOne(d => d.IdBarangNavigation).WithMany(p => p.Transaksis)
                .HasForeignKey(d => d.IdBarang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transaksi_Barang");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Transaksis)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transaksi_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("PK__Users__D2D1463713F17432");

            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.Alamat)
                .HasMaxLength(150)
                .HasColumnName("alamat");
            entity.Property(e => e.Fullname)
                .HasMaxLength(50)
                .HasColumnName("fullname");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .HasColumnName("password");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasColumnName("role");
            entity.Property(e => e.Telpon)
                .HasMaxLength(20)
                .HasColumnName("telpon");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
