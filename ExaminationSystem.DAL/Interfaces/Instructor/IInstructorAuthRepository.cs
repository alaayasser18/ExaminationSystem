using ExaminationSystem.Models.Entities;

namespace ExaminationSystem.DAL.Interfaces.Instructor;

/// <summary>
/// Data access contract for name-based instructor identification.
/// </summary>
public interface IInstructorAuthRepository
{
    /// <summary>
    /// Retrieves all instructors matching the specified name using <c>dbo.sp_Instructor_Login</c>.
    /// </summary>
    /// <param name="instructorName">The trimmed instructor name to look up.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>All matching <see cref="Models.Entities.Instructor"/> records ordered by InstructorID.</returns>
    Task<IReadOnlyList<Models.Entities.Instructor>> GetByNameAsync(
        string instructorName,
        CancellationToken cancellationToken = default);
}
