using System.ComponentModel.DataAnnotations;

namespace KTGK.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Vui long nhap ten dang nhap.")]
    [Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui long nhap email.")]
    [EmailAddress(ErrorMessage = "Email khong hop le.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui long nhap mat khau.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mat khau phai co it nhat 6 ky tu.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui long nhap lai mat khau.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Mat khau nhap lai khong khop.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
