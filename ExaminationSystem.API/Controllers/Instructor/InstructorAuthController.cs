using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Instructor;

/// <summary>
/// Name-based instructor identification endpoints for local academic demonstration.
/// Does not perform password verification or issue authentication tokens.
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
    /// Identifies an instructor by name, optionally disambiguating duplicate names with <c>instructorId</c>.
    /// </summary>
    /// <param name="request">The login request containing <c>instructorName</c> and optional <c>instructorId</c>.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    /// HTTP 200 with the matched instructor, HTTP 409 with candidate instructors if ambiguous,
    /// HTTP 404 if not found, or HTTP 400 if the request is invalid.
    /// </returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(InstructorLoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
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
            InstructorLoginStatus.Ambiguous => Conflict(CreateAmbiguousProblemDetails(result)),
            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error",
                detail: "An unexpected error occurred while processing your request.")
        };
    }

    private ProblemDetails CreateAmbiguousProblemDetails(InstructorLoginResult result)
    {
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Multiple instructors found",
            Detail = result.ErrorMessage ?? "Please select the correct instructor.",
            Instance = HttpContext.Request.Path
        };

        problemDetails.Extensions["candidates"] = result.Candidates;
        return problemDetails;
    }
}
