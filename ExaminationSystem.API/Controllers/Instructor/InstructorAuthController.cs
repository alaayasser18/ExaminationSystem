using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Instructor;

/// <summary>
/// Instructor identification endpoints for local academic demonstration.
/// Verifies both instructor ID and name; does not perform password verification or issue authentication tokens.
/// </summary>
[ApiController]
[Route("api/instructor")]
public sealed class InstructorAuthController : ControllerBase
{
    private readonly IInstructorAuthService _instructorAuthService;

    public InstructorAuthController(IInstructorAuthService instructorAuthService)
    {
        _instructorAuthService = instructorAuthService;
    }

    /// <summary>
    /// Identifies an instructor using both required <c>instructorId</c> and <c>instructorName</c>.
    /// </summary>
    /// <param name="request">The login request containing the required <c>instructorId</c> and <c>instructorName</c>.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    /// HTTP 200 with the matched instructor, HTTP 404 if the ID and name do not match,
    /// or HTTP 400 if the request is invalid.
    /// </returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(InstructorLoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login(
        [FromBody] InstructorLoginRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _instructorAuthService.LoginAsync(request, cancellationToken);

        return result.Status switch
        {
            InstructorLoginStatus.Success => Ok(result.Instructor),
            InstructorLoginStatus.InvalidRequest => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid request",
                detail: result.ErrorMessage),
            InstructorLoginStatus.NotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Instructor not found",
                detail: result.ErrorMessage),
            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error",
                detail: "An unexpected error occurred while processing your request.")
        };
    }
}
