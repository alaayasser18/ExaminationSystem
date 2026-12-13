namespace ExaminationSystem.BLL.DTOs.Student.Responses;

/// <summary>
/// Response DTO returned after saving or updating an individual answer during an exam.
/// </summary>
public sealed class SavedStudentAnswerResponseDto
{
    public int StudentId { get; set; }
    public int ExamId { get; set; }
    public int QuestionId { get; set; }
    public string? StudentAnswer { get; set; }
    public string Message { get; set; } = string.Empty;
}
