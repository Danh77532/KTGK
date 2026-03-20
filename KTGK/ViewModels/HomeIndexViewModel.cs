namespace KTGK.ViewModels;

public class HomeIndexViewModel
{
    public string SearchTerm { get; set; } = string.Empty;
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public bool IsStudent { get; set; }
    public bool IsAdmin { get; set; }
    public IReadOnlyCollection<int> EnrolledCourseIds { get; set; } = Array.Empty<int>();
    public IReadOnlyCollection<CourseListItemViewModel> Courses { get; set; } = Array.Empty<CourseListItemViewModel>();
}
