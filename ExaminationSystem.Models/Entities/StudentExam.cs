namespace ExaminationSystem.Models.Entities;

public class StudentExam
{
    public int StudentID { get; set; }
    public int ExamID { get; set; }
    public decimal? Score { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? SubmitTime { get; set; }
}
