using Microsoft.AspNetCore.Identity;

namespace KTGK.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
