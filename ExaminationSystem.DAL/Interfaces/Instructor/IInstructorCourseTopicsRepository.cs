using ExaminationSystem.Models.Entities;

namespace ExaminationSystem.DAL.Interfaces.Instructor;

public enum CourseTopicsQueryStatus
{
    Success,
    Forbidden,
    NotFound
}

public sealed class CourseTopicsDataset
{
    public int CourseID { get; init; }
    public IReadOnlyList<Topic> Topics { get; init; } = [];
}

public sealed class CourseTopicsQueryResult
{
    public CourseTopicsQueryStatus Status { get; private init; }
    public CourseTopicsDataset? Data { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static CourseTopicsQueryResult Success(CourseTopicsDataset data) => new()
    {
        Status = CourseTopicsQueryStatus.Success,
        Data = data
    };

    public static CourseTopicsQueryResult Forbidden(string errorMessage) => new()
    {
        Status = CourseTopicsQueryStatus.Forbidden,
        ErrorMessage = errorMessage
    };

    public static CourseTopicsQueryResult NotFound(string errorMessage) => new()
    {
        Status = CourseTopicsQueryStatus.NotFound,
        ErrorMessage = errorMessage
    };
}

/// <summary>
/// Data access contract for retrieving topics assigned to an instructor's course.
/// </summary>
public interface IInstructorCourseTopicsRepository
{
    Task<CourseTopicsQueryResult> GetCourseTopicsAsync(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken = default);
}
