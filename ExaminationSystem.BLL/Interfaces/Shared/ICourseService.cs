using ExaminationSystem.BLL.DTOs.Shared.Responses;

namespace ExaminationSystem.BLL.Interfaces.Shared;

/// <summary>
/// Business service contract for shared course operations.
/// </summary>
public interface ICourseService
{
    /// <summary>
    /// Retrieves all courses mapped to response DTOs.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A read-only list of <see cref="CourseResponseDto"/> items.</returns>
    Task<IReadOnlyList<CourseResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
