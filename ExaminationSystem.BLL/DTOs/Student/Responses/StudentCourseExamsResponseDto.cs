namespace ExaminationSystem.BLL.DTOs.Student.Responses;

/// <summary>
/// Response DTO representing available exams and attempt status for a student's enrolled course.
/// </summary>
public sealed class StudentCourseExamsResponseDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public IReadOnlyList<StudentCourseExamSummaryDto> Exams { get; set; } = [];
}

public sealed class StudentCourseExamSummaryDto
{
    public int ExamId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public int Duration { get; set; }
    public int QuestionsCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? StartTime { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public DateTime? SubmitTime { get; set; }
    public decimal? Score { get; set; }
    public string? Result { get; set; }
    public bool CanStart { get; set; }
    public bool CanResume { get; set; }
    public bool CanViewResult { get; set; }
}
