using ExaminationSystem.BLL.DTOs.Instructor.Responses;

namespace ExaminationSystem.BLL.Interfaces.Instructor;

/// <summary>
/// Business service contract for the Instructor Course Workspace (Overview and Students &amp; Grades).
/// </summary>
public interface IInstructorCourseWorkspaceService
{
    /// <summary>
    /// Retrieves course overview metrics for a course assigned to the specified instructor.
    /// </summary>
    Task<InstructorWorkspaceResult<InstructorCourseOverviewResponseDto>> GetCourseOverviewAsync(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves enrolled students, their latest or exam-specific grades, performance statistics,
    /// and score distribution for a course assigned to the specified instructor.
    /// </summary>
    Task<InstructorWorkspaceResult<InstructorCourseStudentsResponseDto>> GetCourseStudentsAsync(
        int instructorId,
        int courseId,
        int? examId = null,
        CancellationToken cancellationToken = default);
}
