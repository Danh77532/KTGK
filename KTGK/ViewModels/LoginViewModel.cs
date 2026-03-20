using System.ComponentModel.DataAnnotations;

namespace KTGK.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Vui long nhap ten dang nhap.")]
    [Display(Name = "Username hoac Email")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui long nhap mat khau.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ghi nho dang nhap")]
    public bool RememberMe { get; set; }

    public string ReturnUrl { get; set; } = string.Empty;

    public IReadOnlyCollection<ExternalLoginProviderViewModel> ExternalProviders { get; set; } = Array.Empty<ExternalLoginProviderViewModel>();
}

public class ExternalLoginProviderViewModel
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}
