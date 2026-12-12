using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;

namespace ExaminationSystem.BLL.Interfaces.Instructor;

/// <summary>
/// Business service contract for instructor identification by ID and name.
/// </summary>
public interface IInstructorAuthService
{
    /// <summary>
    /// Identifies an instructor by verifying that both <c>InstructorId</c> and <c>InstructorName</c>
    /// match the same instructor record.
    /// </summary>
    /// <param name="request">The login request containing the required instructor ID and name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A typed <see cref="InstructorLoginResult"/> describing the outcome.</returns>
    Task<InstructorLoginResult> LoginAsync(
        InstructorLoginRequestDto request,
        CancellationToken cancellationToken = default);
}
