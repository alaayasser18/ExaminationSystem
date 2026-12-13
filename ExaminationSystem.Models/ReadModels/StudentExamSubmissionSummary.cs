namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing the output of exam submission and automatic correction.
/// </summary>
public sealed class StudentExamSubmissionSummary
{
    public int StudentID { get; set; }
    public int ExamID { get; set; }
    public DateTime? SubmitTime { get; set; }
    public int CorrectAnswers { get; set; }
    public int TotalQuestions { get; set; }
    public decimal FinalScore { get; set; }
}
