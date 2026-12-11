namespace ExaminationSystem.Models.Entities;

public class Choice
{
    public int QuestionID { get; set; }
    public byte ChoiceID { get; set; }
    public string ChoiceText { get; set; } = string.Empty;
}
