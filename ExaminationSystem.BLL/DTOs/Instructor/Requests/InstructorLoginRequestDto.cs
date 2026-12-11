namespace ExaminationSystem.BLL.DTOs.Instructor.Requests;

/// <summary>
/// Request payload for name-based instructor identification.
/// </summary>
public sealed class InstructorLoginRequestDto
{
    /// <summary>
    /// Required instructor name (trimmed; maximum 100 UTF-16 code units).
    /// </summary>
    public string? InstructorName { get; set; }

    /// <summary>
    /// Optional instructor ID used to disambiguate when multiple instructors share the same name.
    /// </summary>
    public int? InstructorId { get; set; }
}
