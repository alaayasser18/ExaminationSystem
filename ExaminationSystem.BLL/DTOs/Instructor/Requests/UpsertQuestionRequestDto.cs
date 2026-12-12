namespace ExaminationSystem.BLL.DTOs.Instructor.Requests;

/// <summary>
/// Request payload for creating or updating a question in the question bank.
/// </summary>
public sealed class UpsertQuestionRequestDto
{
    public string? QuestionText { get; set; }
    public string? QuestionType { get; set; }
    public string? CorrectAnswer { get; set; }
    public IReadOnlyList<QuestionChoiceInputDto>? Choices { get; set; }
}

public sealed class QuestionChoiceInputDto
{
    public string? Value { get; set; }
    public string? Text { get; set; }
}
