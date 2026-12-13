namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing an exam inside a student's enrolled course with optional attempt details.
/// </summary>
public sealed class StudentCourseExamItem
{
    public int ExamID { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public int Duration { get; set; }
    public int QuestionsCount { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? SubmitTime { get; set; }
    public decimal? Score { get; set; }
}
