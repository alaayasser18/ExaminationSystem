namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

public sealed class InstructorCourseQuestionsResponseDto
{
    public int CourseId { get; set; }
    public int TotalQuestions { get; set; }
    public int McqCount { get; set; }
    public int TfCount { get; set; }
    public IReadOnlyList<InstructorQuestionBankItemDto> Questions { get; set; } = [];
}

public sealed class InstructorQuestionBankItemDto
{
    public int QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public string CorrectAnswerText { get; set; } = string.Empty;
    public IReadOnlyList<InstructorExamChoiceDto> Choices { get; set; } = [];
    public bool IsUsedInExam { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}
