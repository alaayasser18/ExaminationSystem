namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing a single row returned by <c>dbo.sp_Report_Instructor_Courses</c>.
/// </summary>
public sealed class InstructorCourseSummary
{
    public int CourseID { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int NumberOfStudents { get; set; }
}
