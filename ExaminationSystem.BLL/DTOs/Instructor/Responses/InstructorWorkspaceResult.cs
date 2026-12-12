namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Outcome status for instructor course workspace operations.
/// </summary>
public enum InstructorWorkspaceStatus
{
    Success,
    InvalidRequest,
    Forbidden,
    NotFound
}

/// <summary>
/// Typed business outcome for instructor course workspace service methods.
/// </summary>
public sealed class InstructorWorkspaceResult<T>
{
    public InstructorWorkspaceStatus Status { get; private init; }
    public T? Data { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static InstructorWorkspaceResult<T> Success(T data) => new()
    {
        Status = InstructorWorkspaceStatus.Success,
        Data = data
    };

    public static InstructorWorkspaceResult<T> InvalidRequest(string errorMessage) => new()
    {
        Status = InstructorWorkspaceStatus.InvalidRequest,
        ErrorMessage = errorMessage
    };

    public static InstructorWorkspaceResult<T> Forbidden(string errorMessage) => new()
    {
        Status = InstructorWorkspaceStatus.Forbidden,
        ErrorMessage = errorMessage
    };

    public static InstructorWorkspaceResult<T> NotFound(string errorMessage) => new()
    {
        Status = InstructorWorkspaceStatus.NotFound,
        ErrorMessage = errorMessage
    };
}
