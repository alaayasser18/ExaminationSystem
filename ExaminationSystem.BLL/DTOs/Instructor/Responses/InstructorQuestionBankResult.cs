namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

public enum InstructorQuestionBankStatus
{
    Success,
    InvalidRequest,
    Forbidden,
    NotFound,
    Conflict
}

public sealed class InstructorQuestionBankResult<T>
{
    public InstructorQuestionBankStatus Status { get; private init; }
    public T? Data { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static InstructorQuestionBankResult<T> Success(T data) => new()
    {
        Status = InstructorQuestionBankStatus.Success,
        Data = data
    };

    public static InstructorQuestionBankResult<T> InvalidRequest(string errorMessage) => new()
    {
        Status = InstructorQuestionBankStatus.InvalidRequest,
        ErrorMessage = errorMessage
    };

    public static InstructorQuestionBankResult<T> Forbidden(string errorMessage) => new()
    {
        Status = InstructorQuestionBankStatus.Forbidden,
        ErrorMessage = errorMessage
    };

    public static InstructorQuestionBankResult<T> NotFound(string errorMessage) => new()
    {
        Status = InstructorQuestionBankStatus.NotFound,
        ErrorMessage = errorMessage
    };

    public static InstructorQuestionBankResult<T> Conflict(string errorMessage) => new()
    {
        Status = InstructorQuestionBankStatus.Conflict,
        ErrorMessage = errorMessage
    };
}
