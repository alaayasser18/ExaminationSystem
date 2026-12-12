namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Response DTO for the Instructor Student Exam Answer Review page.
/// </summary>
public sealed class InstructorStudentAnswersResponseDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public decimal Score { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int IncorrectAnswers { get; set; }
    public int UnansweredQuestions { get; set; }
    public IReadOnlyList<InstructorQuestionReviewDto> Questions { get; set; } = [];
}
