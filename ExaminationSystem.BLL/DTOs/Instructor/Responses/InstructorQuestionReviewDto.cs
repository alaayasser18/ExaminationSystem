namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Response DTO representing a single exam question in the student answer review.
/// </summary>
public sealed class InstructorQuestionReviewDto
{
    public int QuestionNumber { get; set; }
    public int QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public string? StudentAnswer { get; set; }
    public string CorrectAnswer { get; set; } = string.Empty;
    public byte? Grade { get; set; }
    public bool IsCorrect { get; set; }
    public string Status { get; set; } = string.Empty;
    public IReadOnlyList<InstructorChoiceReviewDto> Choices { get; set; } = [];
}
