using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.DAL.Interfaces.Instructor;

/// <summary>
/// Provider-independent outcome status for instructor course workspace stored procedure calls.
/// </summary>
public enum WorkspaceQueryStatus
{
    Success,
    InvalidInput,
    InstructorNotFound,
    CourseNotFound,
    Forbidden,
    ExamNotFound
}

/// <summary>
/// Wraps the result of a workspace repository query along with any translated SQL business error status.
/// </summary>
public sealed class WorkspaceQueryResult<T>
{
    public WorkspaceQueryStatus Status { get; private init; }
    public T? Data { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static WorkspaceQueryResult<T> Success(T data) => new()
    {
        Status = WorkspaceQueryStatus.Success,
        Data = data
    };

    public static WorkspaceQueryResult<T> Failure(WorkspaceQueryStatus status, string errorMessage) => new()
    {
        Status = status,
        ErrorMessage = errorMessage
    };
}

/// <summary>
/// Data access contract for instructor course workspace overview and student grades.
/// </summary>
public interface IInstructorCourseWorkspaceRepository
{
    /// <summary>
    /// Retrieves course overview metrics using <c>dbo.sp_Instructor_Course_Overview</c>.
    /// </summary>
    Task<WorkspaceQueryResult<InstructorCourseOverview>> GetCourseOverviewAsync(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves enrolled students and their latest or exam-specific attempts using
    /// <c>dbo.sp_Instructor_Course_Students_Grades</c>.
    /// </summary>
    Task<WorkspaceQueryResult<IReadOnlyList<InstructorCourseStudentGrade>>> GetCourseStudentsGradesAsync(
        int instructorId,
        int courseId,
        int? examId = null,
        CancellationToken cancellationToken = default);
}
