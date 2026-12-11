using ExaminationSystem.BLL.DTOs.Instructor.Responses;

namespace ExaminationSystem.BLL.Interfaces.Instructor;

/// <summary>
/// Business service contract for retrieving courses assigned to an instructor.
/// </summary>
public interface IInstructorCourseService
{
    /// <summary>
    /// Retrieves courses assigned to the specified instructor, enriched with course descriptions.
    /// </summary>
    /// <param name="instructorId">The instructor identifier (must be greater than zero).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A typed <see cref="InstructorCoursesResult"/> describing the outcome.</returns>
    Task<InstructorCoursesResult> GetCoursesByInstructorIdAsync(
        int instructorId,
        CancellationToken cancellationToken = default);
}
