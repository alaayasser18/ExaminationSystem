namespace ExaminationSystem.BLL.DTOs.Student.Responses;

/// <summary>
/// Response DTO representing an identified student's profile.
/// </summary>
public sealed class StudentProfileResponseDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string? BranchLocation { get; set; }
}
