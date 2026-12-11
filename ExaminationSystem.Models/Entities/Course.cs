namespace ExaminationSystem.Models.Entities;

public class Course
{
    public int CourseID { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
