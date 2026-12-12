namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing a course overview row from <c>dbo.sp_Instructor_Course_Overview</c>.
/// </summary>
public sealed class InstructorCourseOverview
{
    public int CourseID { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int NumberOfStudents { get; set; }
    public int NumberOfExams { get; set; }
    public int NumberOfQuestions { get; set; }
}
