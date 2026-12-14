namespace ExaminationSystem.BLL.DTOs.Student.Responses;

/// <summary>
/// Response DTO representing a student's profile along with academic progress summary counts.
/// </summary>
public sealed class StudentFullProfileResponseDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string? BranchLocation { get; set; }
    public int EnrolledCoursesCount { get; set; }
    public int TotalExamsTaken { get; set; }
    public int CompletedExamsCount { get; set; }
    public decimal? AverageScore { get; set; }
}
