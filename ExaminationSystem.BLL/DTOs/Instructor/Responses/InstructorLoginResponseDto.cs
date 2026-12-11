namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Response DTO representing an identified instructor.
/// </summary>
public sealed class InstructorLoginResponseDto
{
    public int InstructorId { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
}
