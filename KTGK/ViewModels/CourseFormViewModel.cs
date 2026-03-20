using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KTGK.ViewModels;

public class CourseFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Vui long nhap ten hoc phan.")]
    [StringLength(150)]
    [Display(Name = "Ten hoc phan")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui long nhap duong dan hinh anh.")]
    [StringLength(250)]
    [Display(Name = "Hinh anh")]
    public string Image { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "So tin chi phai nam trong khoang 1-10.")]
    [Display(Name = "So tin chi")]
    public int Credits { get; set; }

    [Required(ErrorMessage = "Vui long nhap ten giang vien.")]
    [StringLength(120)]
    [Display(Name = "Giang vien")]
    public string Lecturer { get; set; } = string.Empty;

    [Display(Name = "Danh muc")]
    public int CategoryId { get; set; }

    public IEnumerable<SelectListItem> CategoryOptions { get; set; } = [];
}
