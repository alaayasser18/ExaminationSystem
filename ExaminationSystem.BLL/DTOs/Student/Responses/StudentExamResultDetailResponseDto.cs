namespace ExaminationSystem.BLL.DTOs.Student.Responses;

/// <summary>
/// Response DTO representing a student's completed and graded exam answer review.
/// </summary>
public sealed class StudentExamResultDetailResponseDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime SubmitTime { get; set; }
    public decimal Score { get; set; }
    public int PassMark { get; set; }
    public string Result { get; set; } = string.Empty;
    public bool Passed { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int IncorrectAnswers { get; set; }
    public int UnansweredQuestions { get; set; }
    public IReadOnlyList<StudentQuestionReviewDto> Questions { get; set; } = [];
}

public sealed class StudentQuestionReviewDto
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
    public IReadOnlyList<StudentChoiceReviewDto> Choices { get; set; } = [];
}

public sealed class StudentChoiceReviewDto
{
    public string Value { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public bool IsSelected { get; set; }
}
