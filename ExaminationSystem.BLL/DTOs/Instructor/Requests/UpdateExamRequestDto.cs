using System.ComponentModel.DataAnnotations;

namespace ExaminationSystem.BLL.DTOs.Instructor.Requests;

/// <summary>
/// Request payload for updating an exam's title and duration.
/// </summary>
public sealed class UpdateExamRequestDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Title is required.")]
    public string? Title { get; set; }

    [Required(ErrorMessage = "Duration is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Duration must be greater than zero.")]
    public int? Duration { get; set; }
}
