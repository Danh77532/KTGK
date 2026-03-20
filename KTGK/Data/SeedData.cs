using KTGK.Constants;
using KTGK.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KTGK.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        await context.Database.EnsureCreatedAsync();
        await EnsureRolesAsync(roleManager);
        await EnsureUsersAsync(userManager);
        await EnsureCategoriesAsync(context);
        await EnsureCoursesAsync(context);
    }

    private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var roleName in new[] { RoleNames.Admin, RoleNames.Student })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }

    private static async Task EnsureUsersAsync(UserManager<ApplicationUser> userManager)
    {
        await EnsureUserAsync(
            userManager,
            username: "admin",
            email: "admin@ktgk.local",
            password: "Admin@123",
            roleName: RoleNames.Admin);

        await EnsureUserAsync(
            userManager,
            username: "student",
            email: "student@ktgk.local",
            password: "Student@123",
            roleName: RoleNames.Student);
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string username,
        string email,
        string password,
        string roleName)
    {
        var user = await userManager.FindByNameAsync(username);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = username,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, password);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Khong the tao tai khoan mac dinh '{username}': {string.Join(", ", createResult.Errors.Select(error => error.Description))}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            await userManager.AddToRoleAsync(user, roleName);
        }
    }

    private static async Task EnsureCategoriesAsync(ApplicationDbContext context)
    {
        if (await context.Categories.AnyAsync())
        {
            return;
        }

        context.Categories.AddRange(
            new Category { Id = 1, Name = "Cong nghe thong tin" },
            new Category { Id = 2, Name = "Kinh te" },
            new Category { Id = 3, Name = "Quan tri" },
            new Category { Id = 4, Name = "Ngoai ngu" },
            new Category { Id = 5, Name = "Khoa hoc du lieu" });

        await context.SaveChangesAsync();
    }

    private static async Task EnsureCoursesAsync(ApplicationDbContext context)
    {
        if (await context.Courses.AnyAsync())
        {
            return;
        }

        context.Courses.AddRange(
            new Course
            {
                Id = 1,
                Name = "Lap trinh Web voi ASP.NET Core",
                Image = "/images/course-web.svg",
                Credits = 3,
                Lecturer = "TS. Nguyen Minh Anh",
                CategoryId = 1
            },
            new Course
            {
                Id = 2,
                Name = "Co so du lieu nang cao",
                Image = "/images/course-database.svg",
                Credits = 3,
                Lecturer = "ThS. Tran Hai Nam",
                CategoryId = 1
            },
            new Course
            {
                Id = 3,
                Name = "Phan tich thiet ke he thong",
                Image = "/images/course-systems.svg",
                Credits = 3,
                Lecturer = "TS. Pham Thu Ha",
                CategoryId = 1
            },
            new Course
            {
                Id = 4,
                Name = "Kinh te vi mo",
                Image = "/images/course-economics.svg",
                Credits = 2,
                Lecturer = "ThS. Le Hoai Phuong",
                CategoryId = 2
            },
            new Course
            {
                Id = 5,
                Name = "Marketing so",
                Image = "/images/course-marketing.svg",
                Credits = 3,
                Lecturer = "ThS. Vu Bao Chau",
                CategoryId = 2
            },
            new Course
            {
                Id = 6,
                Name = "Quan tri du an CNTT",
                Image = "/images/course-management.svg",
                Credits = 3,
                Lecturer = "TS. Do Gia Hung",
                CategoryId = 3
            },
            new Course
            {
                Id = 7,
                Name = "Tieng Anh hoc thuat",
                Image = "/images/course-language.svg",
                Credits = 2,
                Lecturer = "ThS. Nguyen Phuong Linh",
                CategoryId = 4
            },
            new Course
            {
                Id = 8,
                Name = "Tri tue nhan tao can ban",
                Image = "/images/course-ai.svg",
                Credits = 4,
                Lecturer = "TS. Hoang Van Khanh",
                CategoryId = 5
            },
            new Course
            {
                Id = 9,
                Name = "Thong ke ung dung",
                Image = "/images/course-data.svg",
                Credits = 3,
                Lecturer = "TS. Mai Thu Trang",
                CategoryId = 5
            },
            new Course
            {
                Id = 10,
                Name = "An toan thong tin",
                Image = "/images/course-security.svg",
                Credits = 3,
                Lecturer = "ThS. Bui Quang Minh",
                CategoryId = 1
            });

        await context.SaveChangesAsync();
    }
}
