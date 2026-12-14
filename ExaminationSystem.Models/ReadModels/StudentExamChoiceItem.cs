namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing a choice option on a student exam question.
/// </summary>
public sealed class StudentExamChoiceItem
{
    public string Value { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}
