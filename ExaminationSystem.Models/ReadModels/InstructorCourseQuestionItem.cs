namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing a question bank item with its choices and exam-usage flag.
/// </summary>
public sealed class InstructorCourseQuestionItem
{
    public int QuestionID { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public string ModelAnswer { get; set; } = string.Empty;
    public int CourseID { get; set; }
    public bool IsUsedInExam { get; set; }
    public IReadOnlyList<InstructorExamChoiceReview> Choices { get; set; } = [];
}
