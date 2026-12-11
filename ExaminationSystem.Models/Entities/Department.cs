namespace ExaminationSystem.Models.Entities;

public class Department
{
    public int DepartmentID { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int BranchID { get; set; }
}
