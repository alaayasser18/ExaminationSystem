namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing a student's exam attempt header for answer review.
/// </summary>
public sealed class InstructorStudentExamReview
{
    public int StudentID { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int ExamID { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int CourseID { get; set; }
    public decimal? Score { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? SubmitTime { get; set; }
}
