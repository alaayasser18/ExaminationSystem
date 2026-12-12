using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.DAL.Interfaces.Instructor;

/// <summary>
/// Provider-independent outcome status for instructor exam management operations.
/// </summary>
public enum InstructorExamQueryStatus
{
    Success,
    InvalidInput,
    Forbidden,
    NotFound,
    Conflict
}

public sealed class InstructorExamQueryResult<T>
{
    public InstructorExamQueryStatus Status { get; private init; }
    public T? Data { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static InstructorExamQueryResult<T> Success(T data) => new()
    {
        Status = InstructorExamQueryStatus.Success,
        Data = data
    };

    public static InstructorExamQueryResult<T> Failure(InstructorExamQueryStatus status, string errorMessage) => new()
    {
        Status = status,
        ErrorMessage = errorMessage
    };
}

public sealed class CourseExamsDataset
{
    public int CourseID { get; init; }
    public int AvailableMcqCount { get; init; }
    public int AvailableTfCount { get; init; }
    public IReadOnlyList<InstructorCourseExamSummary> Exams { get; init; } = [];
}

public sealed class GeneratedExamDataset
{
    public int ExamID { get; init; }
    public string Title { get; init; } = string.Empty;
    public DateTime ExamDate { get; init; }
    public int Duration { get; init; }
    public int CourseID { get; init; }
    public string CourseName { get; init; } = string.Empty;
    public int QuestionsCount { get; init; }
}

public sealed class ExamQuestionsDataset
{
    public InstructorExamHeader Exam { get; init; } = new();
    public int GradedAttemptsCount { get; init; }
    public IReadOnlyList<InstructorExamQuestionDetail> Questions { get; init; } = [];
}

/// <summary>
/// Data access contract for instructor exam management (list, generate, view questions, update, delete).
/// </summary>
public interface IInstructorExamsRepository
{
    Task<InstructorExamQueryResult<CourseExamsDataset>> GetCourseExamsAsync(
        int instructorId, int courseId, CancellationToken cancellationToken = default);

    Task<InstructorExamQueryResult<GeneratedExamDataset>> GenerateExamAsync(
        int instructorId, int courseId, string? title, int duration, int mcqCount, int tfCount,
        CancellationToken cancellationToken = default);

    Task<InstructorExamQueryResult<ExamQuestionsDataset>> GetExamQuestionsAsync(
        int instructorId, int examId, CancellationToken cancellationToken = default);

    Task<InstructorExamQueryResult<InstructorExamHeader>> UpdateExamAsync(
        int instructorId, int examId, string title, int duration,
        CancellationToken cancellationToken = default);

    Task<InstructorExamQueryResult<bool>> DeleteExamAsync(
        int instructorId, int examId, CancellationToken cancellationToken = default);
}
