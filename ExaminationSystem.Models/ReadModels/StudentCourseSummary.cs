namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing a course enrolled by a student along with exam progress counts.
/// </summary>
public sealed class StudentCourseSummary
{
    public int CourseID { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int TotalExamsCount { get; set; }
    public int CompletedExamsCount { get; set; }
    public int InProgressExamsCount { get; set; }
}
