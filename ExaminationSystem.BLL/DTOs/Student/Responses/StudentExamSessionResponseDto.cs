namespace ExaminationSystem.BLL.DTOs.Student.Responses;

/// <summary>
/// Response DTO representing an active exam session for a student (model answers are omitted).
/// </summary>
public sealed class StudentExamSessionResponseDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int ExamId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int Duration { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime ExpiresAt { get; set; }
    public int RemainingSeconds { get; set; }
    public bool IsResumed { get; set; }
    public int TotalQuestions { get; set; }
    public IReadOnlyList<StudentExamQuestionDto> Questions { get; set; } = [];
}

public sealed class StudentExamQuestionDto
{
    public int QuestionNumber { get; set; }
    public int QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public string? SavedAnswer { get; set; }
    public IReadOnlyList<StudentExamChoiceDto> Choices { get; set; } = [];
}

public sealed class StudentExamChoiceDto
{
    public string Value { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}
