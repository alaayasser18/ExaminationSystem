using ExaminationSystem.Models.Entities;
using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.DAL.Interfaces.Student;

public sealed class StudentCourseTopicsDataset
{
    public int CourseID { get; init; }
    public string CourseName { get; init; } = string.Empty;
    public IReadOnlyList<Topic> Topics { get; init; } = [];
}

public sealed class StudentCourseExamsDataset
{
    public int CourseID { get; init; }
    public string CourseName { get; init; } = string.Empty;
    public IReadOnlyList<StudentCourseExamItem> Exams { get; init; } = [];
}

/// <summary>
/// Data access contract for retrieving a student's enrolled courses, course topics, and course exams.
/// </summary>
public interface IStudentCoursesRepository
{
    Task<StudentQueryResult<IReadOnlyList<StudentCourseSummary>>> GetStudentCoursesAsync(
        int studentId, CancellationToken cancellationToken = default);

    Task<StudentQueryResult<StudentCourseTopicsDataset>> GetCourseTopicsAsync(
        int studentId, int courseId, CancellationToken cancellationToken = default);

    Task<StudentQueryResult<StudentCourseExamsDataset>> GetCourseExamsAsync(
        int studentId, int courseId, CancellationToken cancellationToken = default);
}
