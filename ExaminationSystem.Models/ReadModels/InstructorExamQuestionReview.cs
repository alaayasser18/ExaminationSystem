namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing a single exam question and its choices, model answer, and student answer.
/// </summary>
public sealed class InstructorExamQuestionReview
{
    public int QuestionNumber { get; set; }
    public int QuestionID { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public string ModelAnswer { get; set; } = string.Empty;
    public string? StudentAnswer { get; set; }
    public byte? Grade { get; set; }
    public IReadOnlyList<InstructorExamChoiceReview> Choices { get; set; } = [];
}
