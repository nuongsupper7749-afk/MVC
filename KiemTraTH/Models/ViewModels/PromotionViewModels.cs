namespace KiemTraTH.Models.ViewModels;

public class PromotionProductItemViewModel
{
    public int ProductId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Image { get; set; }
    public string CategoryTitle { get; set; } = string.Empty;
    public int Price { get; set; }
    public int PriceSale { get; set; }
    public int Quantity { get; set; }
    public int DiscountPercent { get; set; }
    public double AverageStar { get; set; }
    public int ApprovedReviewCount { get; set; }
}

public class PromotionIndexViewModel
{
    public int? CategoryProductId { get; set; }
    public int? MinPrice { get; set; }
    public int? MaxPrice { get; set; }
    public List<TbProductCategory> Categories { get; set; } = new();
    public List<PromotionProductItemViewModel> Products { get; set; } = new();
}
