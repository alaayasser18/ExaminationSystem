namespace ExaminationSystem.BLL.DTOs.Instructor.Requests;

/// <summary>
/// Request payload for generating a new randomized exam for a course.
/// </summary>
public sealed class GenerateExamRequestDto
{
    public string? Title { get; set; }
    public int? Duration { get; set; }
    public int? McqCount { get; set; }
    public int? TfCount { get; set; }
}
