using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Instructor;

/// <summary>
/// Endpoints for retrieving enrolled students, grades, statistics, and score distribution for an instructor's course.
/// </summary>
[ApiController]
[Route("api/instructor/{instructorId}/courses/{courseId}/students")]
public sealed class InstructorCourseStudentsController : ControllerBase
{
    private readonly IInstructorCourseWorkspaceService _workspaceService;

    public InstructorCourseStudentsController(IInstructorCourseWorkspaceService workspaceService)
    {
        _workspaceService = workspaceService;
    }

    /// <summary>
    /// Retrieves enrolled students, their latest or exam-specific attempts, performance statistics,
    /// and score distribution for a course assigned to the specified instructor.
    /// </summary>
    /// <param name="instructorId">The instructor identifier (positive integer).</param>
    /// <param name="courseId">The course identifier (positive integer).</param>
    /// <param name="examId">Optional exam identifier to filter attempts to a specific exam in the course.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    [HttpGet]
    [ProducesResponseType(typeof(InstructorCourseStudentsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetStudents(
        int instructorId,
        int courseId,
        [FromQuery] int? examId,
        CancellationToken cancellationToken)
    {
        var result = await _workspaceService.GetCourseStudentsAsync(
            instructorId, courseId, examId, cancellationToken);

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
