namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing a single stored choice for an MCQ question.
/// </summary>
public sealed class InstructorExamChoiceReview
{
    public string Value { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}
