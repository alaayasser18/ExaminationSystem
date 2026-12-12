namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing a course exam with its recorded attempt count.
/// </summary>
public sealed class InstructorCourseExamSummary
{
    public int ExamID { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public int Duration { get; set; }
    public int AttemptsCount { get; set; }
}
