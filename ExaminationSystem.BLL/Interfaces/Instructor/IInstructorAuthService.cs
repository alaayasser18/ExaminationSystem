using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;

namespace ExaminationSystem.BLL.Interfaces.Instructor;

/// <summary>
/// Business service contract for name-based instructor identification.
/// </summary>
public interface IInstructorAuthService
{
    /// <summary>
    /// Identifies an instructor by name and optional disambiguating ID.
    /// </summary>
    /// <param name="request">The login request containing the instructor name and optional ID.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A typed <see cref="InstructorLoginResult"/> describing the outcome.</returns>
    Task<InstructorLoginResult> LoginAsync(
        InstructorLoginRequestDto request,
        CancellationToken cancellationToken = default);
}
