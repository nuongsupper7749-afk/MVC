using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KiemTraTH.Models;

[Table("tb_Product")]
public partial class TbProduct
{
    [Key]
    public int ProductId { get; set; }

    [StringLength(250)]
    public string? Title { get; set; }

    [StringLength(250)]
    public string? Alias { get; set; }

    public int? CategoryProductId { get; set; }

    [StringLength(4000)]
    public string? Description { get; set; }

    public string? Detail { get; set; }

    [StringLength(500)]
    public string? Image { get; set; }

    public int? Price { get; set; }

    public int? PriceSale { get; set; }

    public int? Quantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    [StringLength(150)]
    public string? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifiedDate { get; set; }

    [StringLength(150)]
    public string? ModifiedBy { get; set; }

    public bool IsNew { get; set; }

    public bool IsBestSeller { get; set; }

    public int? UnitInStock { get; set; }

    public bool IsActive { get; set; }

    public int? Star { get; set; }

    [ForeignKey(nameof(CategoryProductId))]
    public virtual TbProductCategory? CategoryProduct { get; set; }

    public virtual ICollection<TbProductReview> TbProductReviews { get; set; } = new List<TbProductReview>();
}
