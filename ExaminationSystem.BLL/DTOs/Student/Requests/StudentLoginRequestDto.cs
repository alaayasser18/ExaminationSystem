using System.ComponentModel.DataAnnotations;

namespace ExaminationSystem.BLL.DTOs.Student.Requests;

/// <summary>
/// Request payload for student identification using both ID and name.
/// </summary>
public sealed class StudentLoginRequestDto
{
    /// <summary>
    /// Required positive student identifier.
    /// </summary>
    [Required(ErrorMessage = "StudentId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "StudentId must be a positive integer.")]
    public int? StudentId { get; set; }

    /// <summary>
    /// Required student name (trimmed; maximum 100 characters after trimming).
    /// </summary>
    [Required(AllowEmptyStrings = false, ErrorMessage = "StudentName is required.")]
    public string? StudentName { get; set; }
}
