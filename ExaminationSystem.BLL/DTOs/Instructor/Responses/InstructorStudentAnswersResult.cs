namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Outcome status for retrieving a student's exam answer review.
/// </summary>
public enum InstructorStudentAnswersStatus
{
    Success,
    InvalidRequest,
    Forbidden,
    NotFound,
    Conflict
}

/// <summary>
/// Typed business outcome for <see cref="Interfaces.Instructor.IInstructorStudentAnswersService.GetStudentExamAnswersAsync"/>.
/// </summary>
public sealed class InstructorStudentAnswersResult
{
    public InstructorStudentAnswersStatus Status { get; private init; }
    public InstructorStudentAnswersResponseDto? Data { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static InstructorStudentAnswersResult Success(InstructorStudentAnswersResponseDto data) => new()
    {
        Status = InstructorStudentAnswersStatus.Success,
        Data = data
    };

    public static InstructorStudentAnswersResult InvalidRequest(string errorMessage) => new()
    {
        Status = InstructorStudentAnswersStatus.InvalidRequest,
        ErrorMessage = errorMessage
    };

    public static InstructorStudentAnswersResult Forbidden(string errorMessage) => new()
    {
        Status = InstructorStudentAnswersStatus.Forbidden,
        ErrorMessage = errorMessage
    };

    public static InstructorStudentAnswersResult NotFound(string errorMessage) => new()
    {
        Status = InstructorStudentAnswersStatus.NotFound,
        ErrorMessage = errorMessage
    };

    public static InstructorStudentAnswersResult Conflict(string errorMessage) => new()
    {
        Status = InstructorStudentAnswersStatus.Conflict,
        ErrorMessage = errorMessage
    };
}
