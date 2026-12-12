using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.DAL.Interfaces.Instructor;

/// <summary>
/// Outcome status for retrieving a student's exam answer review.
/// </summary>
public enum StudentAnswersQueryStatus
{
    Success,
    Forbidden,
    NotFound,
    Conflict
}

/// <summary>
/// Data access payload containing the validated exam attempt header and all exam questions with student answers.
/// </summary>
public sealed class StudentExamAnswersDataset
{
    public InstructorStudentExamReview Attempt { get; init; } = new();
    public IReadOnlyList<InstructorExamQuestionReview> Questions { get; init; } = [];
}

/// <summary>
/// Wraps the outcome of querying a student's exam answer review.
/// </summary>
public sealed class StudentAnswersQueryResult
{
    public StudentAnswersQueryStatus Status { get; private init; }
    public StudentExamAnswersDataset? Data { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static StudentAnswersQueryResult Success(StudentExamAnswersDataset data) => new()
    {
        Status = StudentAnswersQueryStatus.Success,
        Data = data
    };

    public static StudentAnswersQueryResult Forbidden(string errorMessage) => new()
    {
        Status = StudentAnswersQueryStatus.Forbidden,
        ErrorMessage = errorMessage
    };

    public static StudentAnswersQueryResult NotFound(string errorMessage) => new()
    {
        Status = StudentAnswersQueryStatus.NotFound,
        ErrorMessage = errorMessage
    };

    public static StudentAnswersQueryResult Conflict(string errorMessage) => new()
    {
        Status = StudentAnswersQueryStatus.Conflict,
        ErrorMessage = errorMessage
    };
}

/// <summary>
/// Data access contract for retrieving a student's completed exam answer review for an instructor.
/// </summary>
public interface IInstructorStudentAnswersRepository
{
    /// <summary>
    /// Validates instructor, exam, teaching assignment, student enrollment, and completed attempt,
    /// then loads all exam questions, choices, model answers, and student answers.
    /// </summary>
    Task<StudentAnswersQueryResult> GetStudentExamAnswersAsync(
        int instructorId,
        int examId,
        int studentId,
        CancellationToken cancellationToken = default);
}
