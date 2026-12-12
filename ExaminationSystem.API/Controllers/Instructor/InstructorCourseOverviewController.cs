using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Instructor;

/// <summary>
/// Endpoints for retrieving an instructor's course overview metrics.
/// </summary>
[ApiController]
[Route("api/instructor/{instructorId}/courses/{courseId}/overview")]
public sealed class InstructorCourseOverviewController : ControllerBase
{
    private readonly IInstructorCourseWorkspaceService _workspaceService;

    public InstructorCourseOverviewController(IInstructorCourseWorkspaceService workspaceService)
    {
        _workspaceService = workspaceService;
    }

    /// <summary>
    /// Retrieves course overview details (description, student count, exam count, question count)
    /// for a course assigned to the specified instructor.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(InstructorCourseOverviewResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetOverview(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken)
    {
        var result = await _workspaceService.GetCourseOverviewAsync(instructorId, courseId, cancellationToken);

        return result.Status switch
        {
            InstructorWorkspaceStatus.Success => Ok(result.Data),
            InstructorWorkspaceStatus.InvalidRequest => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid request",
                detail: result.ErrorMessage),
            InstructorWorkspaceStatus.Forbidden => Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Forbidden",
                detail: result.ErrorMessage),
            InstructorWorkspaceStatus.NotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Resource not found",
                detail: result.ErrorMessage),
            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error",
                detail: "An unexpected error occurred while processing your request.")
        };
    }
}
