using System.ComponentModel.DataAnnotations;

namespace KTGK.Models;

public class Enrollment
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    public int CourseId { get; set; }

    public Course? Course { get; set; }

    [Display(Name = "Enroll Date")]
    public DateTime EnrollDate { get; set; }
}
