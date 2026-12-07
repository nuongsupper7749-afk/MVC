using System.ComponentModel.DataAnnotations;

namespace KiemTraTH.Models.ViewModels;

public class ProductReviewCreateViewModel
{
    [Required]
    public int ProductId { get; set; }

    public string? ProductTitle { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(50, ErrorMessage = "Họ và tên tối đa 50 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
    [StringLength(50, ErrorMessage = "Email tối đa 50 ký tự.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [StringLength(50, ErrorMessage = "Số điện thoại tối đa 50 ký tự.")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn số sao.")]
    [Range(1, 5, ErrorMessage = "Số sao phải từ 1 đến 5.")]
    [Display(Name = "Đánh giá (Sao)")]
    public int Star { get; set; } = 5;

    [Required(ErrorMessage = "Vui lòng nhập nội dung đánh giá.")]
    [StringLength(200, ErrorMessage = "Nội dung đánh giá tối đa 200 ký tự.")]
    [Display(Name = "Nội dung đánh giá")]
    public string Detail { get; set; } = string.Empty;
}
