namespace KTGK.ViewModels;

public class MyCoursesViewModel
{
    public string UserName { get; set; } = string.Empty;
    public IReadOnlyCollection<MyCourseItemViewModel> Courses { get; set; } = Array.Empty<MyCourseItemViewModel>();
}

public class MyCourseItemViewModel
{
    public int CourseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Lecturer { get; set; } = string.Empty;
    public int Credits { get; set; }
    public DateTime EnrollDate { get; set; }
}
