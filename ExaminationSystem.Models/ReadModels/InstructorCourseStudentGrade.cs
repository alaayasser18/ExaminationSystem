namespace ExaminationSystem.Models.ReadModels;

/// <summary>
/// Read model representing a student grade row from <c>dbo.sp_Instructor_Course_Students_Grades</c>.
/// </summary>
public sealed class InstructorCourseStudentGrade
{
    public int StudentID { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int? ExamID { get; set; }
    public string? ExamTitle { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? SubmitTime { get; set; }
    public decimal? Score { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Result { get; set; }
}
