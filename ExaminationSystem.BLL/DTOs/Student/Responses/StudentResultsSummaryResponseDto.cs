namespace ExaminationSystem.BLL.DTOs.Student.Responses;

/// <summary>
/// Response DTO representing a student's exam attempt history and overall summary statistics.
/// </summary>
public sealed class StudentResultsSummaryResponseDto
{
    public int StudentId { get; set; }
    public int TotalAttempts { get; set; }
    public int CompletedExams { get; set; }
    public int PassedExams { get; set; }
    public int FailedExams { get; set; }
    public decimal? AverageScore { get; set; }
    public int PassMark { get; set; }
    public IReadOnlyList<StudentExamResultItemDto> Results { get; set; } = [];
}

public sealed class StudentExamResultItemDto
{
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public int Duration { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? SubmitTime { get; set; }
    public decimal? Score { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Result { get; set; }
    public bool CanViewReview { get; set; }
}
