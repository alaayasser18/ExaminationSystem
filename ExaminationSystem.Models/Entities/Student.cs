namespace ExaminationSystem.Models.Entities;

public class Student
{
    public int StudentID { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; }
    public int DepartmentID { get; set; }
}
