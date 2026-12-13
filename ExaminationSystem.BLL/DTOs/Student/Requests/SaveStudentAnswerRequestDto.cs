namespace ExaminationSystem.BLL.DTOs.Student.Requests;

/// <summary>
/// Request payload for saving or updating a single answer during an active exam attempt.
/// </summary>
public sealed class SaveStudentAnswerRequestDto
{
    /// <summary>
    /// Selected answer ("1"-"4" for MCQ, "T"/"True"/"F"/"False" for TF, or null to clear).
    /// </summary>
    public string? StudentAnswer { get; set; }
}
