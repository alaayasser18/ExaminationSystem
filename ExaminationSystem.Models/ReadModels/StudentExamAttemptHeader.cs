namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing a student's exam attempt enriched with exam and course metadata.
/// </summary>
public sealed class StudentExamAttemptHeader
{
    public int StudentID { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int ExamID { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int CourseID { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public int Duration { get; set; }
    public decimal? Score { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? SubmitTime { get; set; }
}
