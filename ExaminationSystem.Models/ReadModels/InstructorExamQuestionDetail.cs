namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing an exam question, choices, model answer, and graded attempt counts.
/// </summary>
public sealed class InstructorExamQuestionDetail
{
    public int QuestionNumber { get; set; }
    public int QuestionID { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public string ModelAnswer { get; set; } = string.Empty;
    public int CorrectAnswersCount { get; set; }
    public IReadOnlyList<InstructorExamChoiceReview> Choices { get; set; } = [];
}
