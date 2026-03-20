using System.Diagnostics;
using System.Security.Claims;
using KTGK.Constants;
using KTGK.Data;
using KTGK.Models;
using KTGK.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KTGK.Controllers;

public class HomeController : Controller
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("")]
    [HttpGet("courses")]
    public async Task<IActionResult> Index(string? searchTerm, int page = 1)
    {
        page = Math.Max(page, 1);

        var query = _context.Courses
            .AsNoTracking()
            .Include(course => course.Category)
            .OrderBy(course => course.Name)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var keyword = searchTerm.Trim();
            query = query.Where(course => EF.Functions.Like(course.Name, $"%{keyword}%"));
        }

        var totalCourses = await query.CountAsync();
        var totalPages = totalCourses == 0 ? 1 : (int)Math.Ceiling(totalCourses / (double)PageSize);
        page = Math.Min(page, totalPages);

        var courses = await query
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(course => new CourseListItemViewModel
            {
                Id = course.Id,
                Name = course.Name,
                Image = course.Image,
                Credits = course.Credits,
                Lecturer = course.Lecturer,
                CategoryName = course.Category!.Name
            })
            .ToListAsync();

        var enrolledCourseIds = Array.Empty<int>();
        var isStudent = User.IsInRole(RoleNames.Student);

        if (isStudent)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrWhiteSpace(userId))
            {
                enrolledCourseIds = await _context.Enrollments
                    .AsNoTracking()
                    .Where(enrollment => enrollment.UserId == userId)
                    .Select(enrollment => enrollment.CourseId)
                    .ToArrayAsync();
            }
        }

        var viewModel = new HomeIndexViewModel
        {
            SearchTerm = searchTerm?.Trim() ?? string.Empty,
            CurrentPage = page,
            TotalPages = totalPages,
            IsStudent = isStudent,
            IsAdmin = User.IsInRole(RoleNames.Admin),
            EnrolledCourseIds = enrolledCourseIds,
            Courses = courses
        };

        return View(viewModel);
    }

    [HttpGet("home/privacy")]
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpGet("home/error")]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
