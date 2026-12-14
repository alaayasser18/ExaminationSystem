namespace ExaminationSystem.DAL.Interfaces.Student;

/// <summary>
/// Provider-independent outcome status for student data access operations.
/// </summary>
public enum StudentQueryStatus
{
    Success,
    InvalidInput,
    Forbidden,
    NotFound,
    Conflict
}

/// <summary>
/// Represents the outcome of a student repository operation.
/// </summary>
public sealed class StudentQueryResult<T>
{
    public StudentQueryStatus Status { get; private init; }
    public T? Data { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static StudentQueryResult<T> Success(T data) => new()
    {
        Status = StudentQueryStatus.Success,
        Data = data
    };

    public static StudentQueryResult<T> Failure(StudentQueryStatus status, string errorMessage) => new()
    {
        Status = status,
        ErrorMessage = errorMessage
    };
}
