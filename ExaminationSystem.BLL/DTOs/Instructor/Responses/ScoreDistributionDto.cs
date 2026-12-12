namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Represents a single score-range bucket in the course score distribution.
/// </summary>
public sealed class ScoreDistributionDto
{
    public string Range { get; set; } = string.Empty;
    public int Count { get; set; }
}
