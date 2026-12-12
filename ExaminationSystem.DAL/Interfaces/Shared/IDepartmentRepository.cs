using ExaminationSystem.Models.Entities;

namespace ExaminationSystem.DAL.Interfaces.Shared;

/// <summary>
/// Data access contract for retrieving department records.
/// </summary>
public interface IDepartmentRepository
{
    /// <summary>
    /// Retrieves a department by its identifier using <c>dbo.sp_Select_Department</c>.
    /// </summary>
    /// <param name="departmentId">The department identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The matching <see cref="Department"/>, or <c>null</c> if not found.</returns>
    Task<Department?> GetByIdAsync(int departmentId, CancellationToken cancellationToken = default);
}
