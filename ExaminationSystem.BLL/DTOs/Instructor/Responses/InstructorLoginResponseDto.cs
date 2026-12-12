namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Response DTO representing an identified instructor's complete profile.
/// </summary>
public sealed class InstructorLoginResponseDto
{
    public int InstructorId { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
}
