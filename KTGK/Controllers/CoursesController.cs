using KTGK.Constants;
using KTGK.Data;
using KTGK.Models;
using KTGK.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KTGK.Controllers;

[Authorize(Roles = RoleNames.Admin)]
[Route("admin/courses")]
public class CoursesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CoursesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var courses = await _context.Courses
            .AsNoTracking()
            .Include(course => course.Category)
            .OrderBy(course => course.Name)
            .ToListAsync();

        return View(courses);
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        return View(await BuildFormViewModelAsync());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormViewModelAsync(model));
        }

        var course = new Course
        {
            Name = model.Name.Trim(),
            Image = model.Image.Trim(),
            Credits = model.Credits,
            Lecturer = model.Lecturer.Trim(),
            CategoryId = model.CategoryId
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        TempData["StatusMessage"] = "Da tao hoc phan moi thanh cong.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course is null)
        {
            return NotFound();
        }

        var model = new CourseFormViewModel
        {
            Id = course.Id,
            Name = course.Name,
            Image = course.Image,
            Credits = course.Credits,
            Lecturer = course.Lecturer,
            CategoryId = course.CategoryId
        };

        return View(await BuildFormViewModelAsync(model));
    }

    [HttpPost("edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CourseFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildFormViewModelAsync(model));
        }

        var course = await _context.Courses.FindAsync(id);

        if (course is null)
        {
            return NotFound();
        }

        course.Name = model.Name.Trim();
        course.Image = model.Image.Trim();
        course.Credits = model.Credits;
        course.Lecturer = model.Lecturer.Trim();
        course.CategoryId = model.CategoryId;

        await _context.SaveChangesAsync();

        TempData["StatusMessage"] = "Da cap nhat hoc phan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (course is null)
        {
            return NotFound();
        }

        return View(course);
    }

    [HttpPost("delete/{id:int}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course is null)
        {
            return NotFound();
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();

        TempData["StatusMessage"] = "Da xoa hoc phan.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<CourseFormViewModel> BuildFormViewModelAsync(CourseFormViewModel? model = null)
    {
        model ??= new CourseFormViewModel();

        model.CategoryOptions = await _context.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .Select(category => new SelectListItem
            {
                Value = category.Id.ToString(),
                Text = category.Name
            })
            .ToListAsync();

        return model;
    }
}
