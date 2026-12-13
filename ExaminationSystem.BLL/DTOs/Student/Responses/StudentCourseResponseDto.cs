namespace ExaminationSystem.BLL.DTOs.Student.Responses;

/// <summary>
/// Response DTO representing an enrolled course for a student.
/// </summary>
public sealed class StudentCourseResponseDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int TotalExamsCount { get; set; }
    public int CompletedExamsCount { get; set; }
    public int InProgressExamsCount { get; set; }
}
