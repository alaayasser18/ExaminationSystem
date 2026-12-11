namespace ExaminationSystem.Models.Entities;

public class Instructor
{
    public int InstructorID { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public int DepartmentID { get; set; }
}
