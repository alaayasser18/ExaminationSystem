using ExaminationSystem.Models.Entities;

namespace ExaminationSystem.DAL.Interfaces.Shared;

/// <summary>
/// Data access contract for retrieving course records.
/// </summary>
public interface ICourseRepository
{
    /// <summary>
    /// Retrieves all courses from the database using <c>dbo.sp_Course_Select</c>.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A read-only list of <see cref="Course"/> entities.</returns>
    Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken cancellationToken = default);
}
