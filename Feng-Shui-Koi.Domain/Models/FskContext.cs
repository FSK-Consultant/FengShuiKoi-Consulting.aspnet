using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Feng_Shui_Koi.Domain.Models;

public partial class FskContext : DbContext
{
    public FskContext()
    {
    }

    public FskContext(DbContextOptions<FskContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Advertising> Advertisings { get; set; }

    public virtual DbSet<Blog> Blogs { get; set; }

    public virtual DbSet<Consulting> Consultings { get; set; }

    public virtual DbSet<ConsultingDetail> ConsultingDetails { get; set; }

    public virtual DbSet<FengShui> FengShuis { get; set; }

    public virtual DbSet<Fish> Fish { get; set; }

    public virtual DbSet<Harmony> Harmonies { get; set; }

    public virtual DbSet<ItemType> ItemTypes { get; set; }

    public virtual DbSet<LifePath> LifePaths { get; set; }

    public virtual DbSet<PaymentPlan> PaymentPlans { get; set; }

    public virtual DbSet<Pond> Ponds { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    private string GetConnectionString()
    {
        IConfiguration config = new ConfigurationBuilder().AddEnvironmentVariables().Build();
        var strConn = config.GetValue<string>("FengShuiKoiConnectionString");
        if (string.IsNullOrEmpty(strConn))
        {
            throw new InvalidOperationException("Connection string is not configured.");
        }
        return strConn;
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer(GetConnectionString());

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Advertising>(entity =>
        {
            entity.ToTable("Advertising");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateAt).HasColumnType("datetime");
            entity.Property(e => e.Description).IsUnicode(false);
            entity.Property(e => e.ExpiredAt).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UpdateAt).HasColumnType("datetime");
            entity.Property(e => e.UrlImg).IsUnicode(false);

            entity.HasOne(d => d.PaymentPlan).WithMany(p => p.Advertisings)
                .HasForeignKey(d => d.PaymentPlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Advertising_PaymendPlan");

            entity.HasOne(d => d.User).WithMany(p => p.Advertisings)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Advertising_User");
        });

        modelBuilder.Entity<Blog>(entity =>
        {
            entity.ToTable("Blog");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateAt).HasColumnType("datetime");
            entity.Property(e => e.Description).IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UpdateAt).HasColumnType("datetime");
            entity.Property(e => e.UrlImg).IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.Blogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Blog_User");
        });

        modelBuilder.Entity<Consulting>(entity =>
        {
            entity.ToTable("Consulting");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).IsUnicode(false);

            entity.HasOne(d => d.FengShui).WithMany(p => p.Consultings)
                .HasForeignKey(d => d.FengShuiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Consulting_FengShui");
        });

        modelBuilder.Entity<ConsultingDetail>(entity =>
        {
            entity.ToTable("ConsultingDetail");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ItemType)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Consulting).WithMany(p => p.ConsultingDetails)
                .HasForeignKey(d => d.ConsultingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConsultingDetail_Consulting");

            entity.HasOne(d => d.Item).WithMany(p => p.ConsultingDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConsultingDetail_ItemType");
        });

        modelBuilder.Entity<FengShui>(entity =>
        {
            entity.ToTable("FengShui");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Description).IsUnicode(false);
            entity.Property(e => e.Direction)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Element)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.LuckyNumber)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Fish>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Size)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UrlImg).IsUnicode(false);

            entity.HasOne(d => d.ItemType).WithMany(p => p.Fish)
                .HasForeignKey(d => d.ItemTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Fish_ItemType");
        });

        modelBuilder.Entity<Harmony>(entity =>
        {
            entity.ToTable("Harmony");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Fish).WithMany(p => p.Harmonies)
                .HasForeignKey(d => d.FishId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Harmony_Fish");

            entity.HasOne(d => d.Pond).WithMany(p => p.Harmonies)
                .HasForeignKey(d => d.PondId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Harmony_Pond");
        });

        modelBuilder.Entity<ItemType>(entity =>
        {
            entity.ToTable("ItemType");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<LifePath>(entity =>
        {
            entity.ToTable("LifePath");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.FengShui).WithMany(p => p.LifePaths)
                .HasForeignKey(d => d.FengShuiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LifePath_FengShui");
        });

        modelBuilder.Entity<PaymentPlan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PaymendPlan");

            entity.ToTable("PaymentPlan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateAt).HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UpdateAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<Pond>(entity =>
        {
            entity.ToTable("Pond");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Material)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Shape)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UrlImg).IsUnicode(false);
            entity.Property(e => e.WaterLevel)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.ItemType).WithMany(p => p.Ponds)
                .HasForeignKey(d => d.ItemTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pond_ItemType");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("Transaction");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.CreateAt).HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Advertising).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.AdvertisingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transaction_Advertising");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateAt).HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FullName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(64)
                .IsUnicode(false);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UpdateAt).HasColumnType("datetime");
            entity.Property(e => e.UrlImg).IsUnicode(false);

            entity.HasOne(d => d.FengShui).WithMany(p => p.Users)
                .HasForeignKey(d => d.FengShuiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_FengShui");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
