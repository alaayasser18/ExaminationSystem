namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Response DTO representing an instructor's course overview metrics.
/// </summary>
public sealed class InstructorCourseOverviewResponseDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int NumberOfStudents { get; set; }
    public int NumberOfExams { get; set; }
    public int NumberOfQuestions { get; set; }
}
