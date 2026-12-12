namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Response DTO for the Students and Grades tab, including statistics, score distribution, and student rows.
/// </summary>
public sealed class InstructorCourseStudentsResponseDto
{
    public int InstructorId { get; set; }
    public int CourseId { get; set; }
    public int? ExamId { get; set; }
    public InstructorCourseStatisticsDto Statistics { get; set; } = new();
    public IReadOnlyList<ScoreDistributionDto> ScoreDistribution { get; set; } = [];
    public IReadOnlyList<InstructorCourseStudentDto> Students { get; set; } = [];
}
