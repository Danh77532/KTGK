using System.Security.Claims;
using KTGK.Constants;
using KTGK.Data;
using KTGK.Models;
using KTGK.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KTGK.Controllers;

[Authorize(Roles = RoleNames.Student)]
[Route("enroll")]
public class EnrollmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EnrollmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("course/{courseId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(int courseId, string? returnUrl = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var courseExists = await _context.Courses.AnyAsync(course => course.Id == courseId);

        if (!courseExists)
        {
            return NotFound();
        }

        var isAlreadyEnrolled = await _context.Enrollments
            .AnyAsync(enrollment => enrollment.UserId == userId && enrollment.CourseId == courseId);

        if (!isAlreadyEnrolled)
        {
            _context.Enrollments.Add(new Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                EnrollDate = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["StatusMessage"] = "Dang ky hoc phan thanh cong.";
        }

        return RedirectToLocal(returnUrl);
    }

    [HttpPost("cancel/{courseId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int courseId, string? returnUrl = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(item => item.UserId == userId && item.CourseId == courseId);

        if (enrollment is not null)
        {
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            TempData["StatusMessage"] = "Da huy dang ky hoc phan.";
        }

        return RedirectToLocal(returnUrl);
    }

    [HttpGet("my-courses")]
    public async Task<IActionResult> MyCourses()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var viewModel = new MyCoursesViewModel
        {
            UserName = User.Identity?.Name ?? "Student",
            Courses = await _context.Enrollments
                .AsNoTracking()
                .Where(enrollment => enrollment.UserId == userId)
                .Include(enrollment => enrollment.Course)
                .OrderByDescending(enrollment => enrollment.EnrollDate)
                .Select(enrollment => new MyCourseItemViewModel
                {
                    CourseId = enrollment.CourseId,
                    Name = enrollment.Course!.Name,
                    Image = enrollment.Course.Image,
                    Lecturer = enrollment.Course.Lecturer,
                    Credits = enrollment.Course.Credits,
                    EnrollDate = enrollment.EnrollDate
                })
                .ToListAsync()
        };

        return View(viewModel);
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}
