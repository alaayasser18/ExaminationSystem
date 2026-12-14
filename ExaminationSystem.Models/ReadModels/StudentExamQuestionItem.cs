namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing an exam question for taking or reviewing a student's exam.
/// </summary>
public sealed class StudentExamQuestionItem
{
    public int QuestionNumber { get; set; }
    public int QuestionID { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public string? StudentAnswer { get; set; }
    public string? ModelAnswer { get; set; }
    public byte? Grade { get; set; }
    public IReadOnlyList<StudentExamChoiceItem> Choices { get; set; } = [];
}
