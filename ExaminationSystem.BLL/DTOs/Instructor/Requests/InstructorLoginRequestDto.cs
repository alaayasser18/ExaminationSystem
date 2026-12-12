using System.ComponentModel.DataAnnotations;

namespace ExaminationSystem.BLL.DTOs.Instructor.Requests;

/// <summary>
/// Request payload for instructor identification using both ID and name.
/// </summary>
public sealed class InstructorLoginRequestDto
{
    /// <summary>
    /// Required positive instructor identifier.
    /// </summary>
    [Required(ErrorMessage = "InstructorId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "InstructorId must be a positive integer.")]
    public int? InstructorId { get; set; }

    /// <summary>
    /// Required instructor name (trimmed; maximum 100 UTF-16 code units after trimming).
    /// </summary>
    [Required(AllowEmptyStrings = false, ErrorMessage = "InstructorName is required.")]
    public string? InstructorName { get; set; }
}
