using ExaminationSystem.Models.Entities;

namespace ExaminationSystem.DAL.Interfaces.Shared;

/// <summary>
/// Data access contract for retrieving branch records.
/// </summary>
public interface IBranchRepository
{
    /// <summary>
    /// Retrieves a branch by its identifier using <c>dbo.sp_Select_Branch</c>.
    /// </summary>
    /// <param name="branchId">The branch identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The matching <see cref="Branch"/>, or <c>null</c> if not found.</returns>
    Task<Branch?> GetByIdAsync(int branchId, CancellationToken cancellationToken = default);
}
