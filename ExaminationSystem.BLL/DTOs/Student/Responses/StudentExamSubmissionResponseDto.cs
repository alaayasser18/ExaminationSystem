namespace ExaminationSystem.BLL.DTOs.Student.Responses;

/// <summary>
/// Response DTO returned after submitting and correcting a student's exam attempt.
/// </summary>
public sealed class StudentExamSubmissionResponseDto
{
    public string Message { get; set; } = string.Empty;
    public int StudentId { get; set; }
    public int ExamId { get; set; }
    public DateTime? SubmitTime { get; set; }
    public int CorrectAnswers { get; set; }
    public int TotalQuestions { get; set; }
    public decimal Score { get; set; }
    public int PassMark { get; set; }
    public string Result { get; set; } = string.Empty;
}
