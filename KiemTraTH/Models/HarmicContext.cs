using Microsoft.EntityFrameworkCore;

namespace KiemTraTH.Models;

public partial class HarmicContext : DbContext
{
    public HarmicContext()
    {
    }

    public HarmicContext(DbContextOptions<HarmicContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TbProduct> TbProducts { get; set; } = null!;
    public virtual DbSet<TbProductCategory> TbProductCategories { get; set; } = null!;
    public virtual DbSet<TbProductReview> TbProductReviews { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TbProductCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryProductId).HasName("PK_tb_ProductCategory");
            entity.ToTable("tb_ProductCategory");
        });

        modelBuilder.Entity<TbProduct>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK_tb_Product");
            entity.ToTable("tb_Product");

            entity.HasOne(d => d.CategoryProduct)
                .WithMany(p => p.TbProducts)
                .HasForeignKey(d => d.CategoryProductId)
                .HasConstraintName("FK_tb_Product_tb_ProductCategory");
        });

        modelBuilder.Entity<TbProductReview>(entity =>
        {
            entity.HasKey(e => e.ProductReviewId).HasName("PK_tb_ProductReview");
            entity.ToTable("tb_ProductReview");

            entity.HasOne(d => d.Product)
                .WithMany(p => p.TbProductReviews)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_tb_ProductReview_tb_Product");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
