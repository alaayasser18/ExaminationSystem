namespace ExaminationSystem.Models.Entities;

public class Question
{
    public int QuestionID { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public string ModelAnswer { get; set; } = string.Empty;
    public int CourseID { get; set; }
}
