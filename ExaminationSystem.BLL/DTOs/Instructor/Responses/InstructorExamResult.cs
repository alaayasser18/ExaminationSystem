namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

public enum InstructorExamStatus
{
    Success,
    InvalidRequest,
    Forbidden,
    NotFound,
    Conflict
}

public sealed class InstructorExamResult<T>
{
    public InstructorExamStatus Status { get; private init; }
    public T? Data { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static InstructorExamResult<T> Success(T data) => new()
    {
        Status = InstructorExamStatus.Success,
        Data = data
    };

    public static InstructorExamResult<T> InvalidRequest(string errorMessage) => new()
    {
        Status = InstructorExamStatus.InvalidRequest,
        ErrorMessage = errorMessage
    };

    public static InstructorExamResult<T> Forbidden(string errorMessage) => new()
    {
        Status = InstructorExamStatus.Forbidden,
        ErrorMessage = errorMessage
    };

    public static InstructorExamResult<T> NotFound(string errorMessage) => new()
    {
        Status = InstructorExamStatus.NotFound,
        ErrorMessage = errorMessage
    };

    public static InstructorExamResult<T> Conflict(string errorMessage) => new()
    {
        Status = InstructorExamStatus.Conflict,
        ErrorMessage = errorMessage
    };
}
