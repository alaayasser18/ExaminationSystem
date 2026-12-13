namespace ExaminationSystem.BLL.Interfaces.Student;

/// <summary>
/// Outcome status for student business service operations.
/// </summary>
public enum StudentServiceStatus
{
    Success,
    InvalidRequest,
    Forbidden,
    NotFound,
    Conflict
}

/// <summary>
/// Represents the typed result of a student business service operation.
/// </summary>
public sealed class StudentServiceResult<T>
{
    public StudentServiceStatus Status { get; private init; }
    public T? Data { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static StudentServiceResult<T> Success(T data) => new()
    {
        Status = StudentServiceStatus.Success,
        Data = data
    };

    public static StudentServiceResult<T> InvalidRequest(string message) => new()
    {
        Status = StudentServiceStatus.InvalidRequest,
        ErrorMessage = message
    };

    public static StudentServiceResult<T> Forbidden(string message) => new()
    {
        Status = StudentServiceStatus.Forbidden,
        ErrorMessage = message
    };

    public static StudentServiceResult<T> NotFound(string message) => new()
    {
        Status = StudentServiceStatus.NotFound,
        ErrorMessage = message
    };

    public static StudentServiceResult<T> Conflict(string message) => new()
    {
        Status = StudentServiceStatus.Conflict,
        ErrorMessage = message
    };
}
