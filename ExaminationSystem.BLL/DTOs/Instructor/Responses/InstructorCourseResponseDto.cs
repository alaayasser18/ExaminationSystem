namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Response DTO representing a course assigned to an instructor, including description and student count.
/// </summary>
public sealed class InstructorCourseResponseDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int NumberOfStudents { get; set; }
}
