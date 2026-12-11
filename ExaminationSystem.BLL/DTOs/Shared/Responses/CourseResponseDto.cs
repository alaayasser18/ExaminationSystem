namespace ExaminationSystem.BLL.DTOs.Shared.Responses;

/// <summary>
/// Public response DTO representing a course.
/// </summary>
public sealed class CourseResponseDto
{
    public int CourseID { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
