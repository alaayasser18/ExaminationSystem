namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing an exam header with course metadata.
/// </summary>
public sealed class InstructorExamHeader
{
    public int ExamID { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public int Duration { get; set; }
    public int CourseID { get; set; }
    public string CourseName { get; set; } = string.Empty;
}
