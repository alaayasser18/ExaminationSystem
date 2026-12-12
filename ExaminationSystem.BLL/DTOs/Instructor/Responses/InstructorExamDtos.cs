namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

public sealed class InstructorCourseExamsResponseDto
{
    public int CourseId { get; set; }
    public int AvailableMcqCount { get; set; }
    public int AvailableTfCount { get; set; }
    public IReadOnlyList<InstructorExamSummaryDto> Exams { get; set; } = [];
}

public sealed class InstructorExamSummaryDto
{
    public int ExamId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public int Duration { get; set; }
    public int AttemptsCount { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}

public sealed class GeneratedExamResponseDto
{
    public int ExamId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public int Duration { get; set; }
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int QuestionsCount { get; set; }
}

public sealed class UpdatedExamResponseDto
{
    public int ExamId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public int Duration { get; set; }
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
}

public sealed class InstructorExamQuestionsResponseDto
{
    public int ExamId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public int Duration { get; set; }
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int TotalQuestions { get; set; }
    public int GradedAttemptsCount { get; set; }
    public IReadOnlyList<InstructorExamQuestionItemDto> Questions { get; set; } = [];
}

public sealed class InstructorExamQuestionItemDto
{
    public int QuestionNumber { get; set; }
    public int QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public int GradedAttemptsCount { get; set; }
    public int CorrectAnswersCount { get; set; }
    public decimal? CorrectPercentage { get; set; }
    public IReadOnlyList<InstructorExamChoiceDto> Choices { get; set; } = [];
}

public sealed class InstructorExamChoiceDto
{
    public string Value { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}
