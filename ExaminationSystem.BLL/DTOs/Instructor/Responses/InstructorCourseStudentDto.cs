namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Response DTO representing an enrolled student and their exam attempt status/grade.
/// </summary>
public sealed class InstructorCourseStudentDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int? ExamId { get; set; }
    public string? ExamTitle { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? StartTime { get; set; }
    public DateTime? SubmitTime { get; set; }
    public decimal? Score { get; set; }
    public string? Result { get; set; }
}
