namespace ExaminationSystem.Models.Entities;

public class Exam
{
    public int ExamID { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public int Duration { get; set; }
    public int CourseID { get; set; }
}
