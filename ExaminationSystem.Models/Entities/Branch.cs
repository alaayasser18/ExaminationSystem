namespace ExaminationSystem.Models.Entities;

public class Branch
{
    public int BranchID { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string? BranchLocation { get; set; }
}
