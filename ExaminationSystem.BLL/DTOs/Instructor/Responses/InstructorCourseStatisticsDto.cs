namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Aggregated performance statistics computed from the enrolled students' graded attempts.
/// </summary>
public sealed class InstructorCourseStatisticsDto
{
    public int EnrolledStudents { get; set; }
    public int TookExam { get; set; }
    public int GradedStudents { get; set; }
    public int Passed { get; set; }
    public int Failed { get; set; }
    public int PassMark { get; set; }
    public decimal? PassRate { get; set; }
    public decimal? AverageScore { get; set; }
    public decimal? HighestScore { get; set; }
    public decimal? LowestScore { get; set; }
}
