namespace ExaminationSystem.Models.Entities;

public class StudentExamQuestion
{
    public int StudentID { get; set; }
    public int ExamID { get; set; }
    public int QuestionID { get; set; }
    public string? StudentAnswer { get; set; }
    public byte? Grade { get; set; }
}
