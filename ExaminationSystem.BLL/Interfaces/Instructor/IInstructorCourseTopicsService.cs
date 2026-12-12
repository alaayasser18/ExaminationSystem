using ExaminationSystem.BLL.DTOs.Instructor.Responses;

namespace ExaminationSystem.BLL.Interfaces.Instructor;

/// <summary>
/// Business service contract for retrieving course topics for an instructor.
/// </summary>
public interface IInstructorCourseTopicsService
{
    Task<InstructorWorkspaceResult<InstructorCourseTopicsResponseDto>> GetCourseTopicsAsync(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken = default);
}
