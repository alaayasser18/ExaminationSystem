using System.ComponentModel.DataAnnotations;

namespace ExaminationSystem.BLL.DTOs.Student.Requests;

/// <summary>
/// Request payload for entering a course exam using student name (and optional student ID) plus course ID.
/// </summary>
public sealed class StudentEnterExamRequestDto
{
    /// <summary>
    /// Optional positive student identifier (required if multiple students share the same name).
    /// </summary>
    public int? StudentId { get; set; }

    /// <summary>
    /// Required student name.
    /// </summary>
    [Required(AllowEmptyStrings = false, ErrorMessage = "StudentName is required.")]
    public string? StudentName { get; set; }

    /// <summary>
    /// Required positive course identifier.
    /// </summary>
    [Required(ErrorMessage = "CourseId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "CourseId must be a positive integer.")]
    public int? CourseId { get; set; }

    /// <summary>
    /// Optional positive exam identifier within the course. If omitted, resumes an active exam or starts the next available one.
    /// </summary>
    public int? ExamId { get; set; }
}
