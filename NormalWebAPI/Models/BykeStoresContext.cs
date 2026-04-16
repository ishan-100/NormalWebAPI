using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace NormalWebAPI.Models
{
    public partial class BykeStoresContext : DbContext
    {
        public BykeStoresContext() { }
        public BykeStoresContext(DbContextOptions<BykeStoresContext> options) : base(options)
        { }

        public virtual DbSet<Brand> Brands { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer("server=DESKTOP-6B6KT5K; Database=BykeStoreDb; Integrated Security=True; Trusted_Connection=True; TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuider)
        {
            modelBuider.Entity<Brand>(entity =>
            {
                entity.HasKey(e => e.BrandId).HasName("PK__brands__5E5ABE275BB7DEIA");
                entity.ToTable("brands", "production");

                entity.Property(e => e.BrandId).HasColumnName("brand_id");
                entity.Property(e => e.BrandName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("brand_name");
            });

            OnModelCreatingPartial(modelBuider);
        }
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
