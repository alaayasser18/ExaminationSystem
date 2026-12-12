using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.DAL.Interfaces.Instructor;

public enum QuestionBankQueryStatus
{
    Success,
    InvalidInput,
    Forbidden,
    NotFound,
    Conflict
}

public sealed class QuestionBankQueryResult<T>
{
    public QuestionBankQueryStatus Status { get; private init; }
    public T? Data { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static QuestionBankQueryResult<T> Success(T data) => new()
    {
        Status = QuestionBankQueryStatus.Success,
        Data = data
    };

    public static QuestionBankQueryResult<T> Failure(QuestionBankQueryStatus status, string errorMessage) => new()
    {
        Status = status,
        ErrorMessage = errorMessage
    };
}

public sealed class CourseQuestionBankDataset
{
    public int CourseID { get; init; }
    public IReadOnlyList<InstructorCourseQuestionItem> Questions { get; init; } = [];
}

/// <summary>
/// Data access contract for instructor question bank management (list, add, update, delete).
/// </summary>
public interface IInstructorQuestionBankRepository
{
    Task<QuestionBankQueryResult<CourseQuestionBankDataset>> GetCourseQuestionsAsync(
        int instructorId, int courseId, CancellationToken cancellationToken = default);

    Task<QuestionBankQueryResult<InstructorCourseQuestionItem>> CreateQuestionAsync(
        int instructorId,
        int courseId,
        string questionText,
        string questionType,
        string modelAnswer,
        IReadOnlyList<(byte ChoiceId, string ChoiceText)> choices,
        CancellationToken cancellationToken = default);

    Task<QuestionBankQueryResult<InstructorCourseQuestionItem>> UpdateQuestionAsync(
        int instructorId,
        int questionId,
        string questionText,
        string expectedQuestionType,
        string modelAnswer,
        IReadOnlyList<(byte ChoiceId, string ChoiceText)> choices,
        CancellationToken cancellationToken = default);

    Task<QuestionBankQueryResult<bool>> DeleteQuestionAsync(
        int instructorId, int questionId, CancellationToken cancellationToken = default);
}
