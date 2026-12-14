using System.ComponentModel.DataAnnotations;

namespace ExaminationSystem.BLL.DTOs.Student.Requests;

/// <summary>
/// Request payload for submitting an exam attempt (delta/upsert semantics; empty array submits saved draft answers).
/// </summary>
public sealed class SubmitExamRequestDto
{
    public List<SubmitAnswerItemDto> Answers { get; set; } = [];
}

/// <summary>
/// Single question answer item inside a submit-exam payload.
/// </summary>
public sealed class SubmitAnswerItemDto
{
    [Required(ErrorMessage = "QuestionId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "QuestionId must be a positive integer.")]
    public int? QuestionId { get; set; }

    public string? StudentAnswer { get; set; }
}
