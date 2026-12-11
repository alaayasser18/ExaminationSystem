namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Outcome status for an instructor login attempt.
/// </summary>
public enum InstructorLoginStatus
{
    Success,
    InvalidRequest,
    NotFound,
    Ambiguous
}

/// <summary>
/// Typed business outcome for <see cref="Interfaces.Instructor.IInstructorAuthService.LoginAsync"/>.
/// </summary>
public sealed class InstructorLoginResult
{
    public InstructorLoginStatus Status { get; private init; }
    public InstructorLoginResponseDto? Instructor { get; private init; }
    public IReadOnlyList<InstructorLoginResponseDto> Candidates { get; private init; } = [];
    public string? ErrorMessage { get; private init; }

    public static InstructorLoginResult Success(InstructorLoginResponseDto instructor) => new()
    {
        Status = InstructorLoginStatus.Success,
        Instructor = instructor
    };

    public static InstructorLoginResult InvalidRequest(string errorMessage) => new()
    {
        Status = InstructorLoginStatus.InvalidRequest,
        ErrorMessage = errorMessage
    };

    public static InstructorLoginResult NotFound(string errorMessage) => new()
    {
        Status = InstructorLoginStatus.NotFound,
        ErrorMessage = errorMessage
    };

    public static InstructorLoginResult Ambiguous(IReadOnlyList<InstructorLoginResponseDto> candidates) => new()
    {
        Status = InstructorLoginStatus.Ambiguous,
        Candidates = candidates,
        ErrorMessage = "Please select the correct instructor."
    };
}
