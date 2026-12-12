using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Instructor;

/// <summary>
/// Read-only endpoint for retrieving topics associated with an instructor's course.
/// </summary>
[ApiController]
[Route("api/instructor/{instructorId}/courses/{courseId}/topics")]
public sealed class InstructorCourseTopicsController : ControllerBase
{
    private readonly IInstructorCourseTopicsService _topicsService;

    public InstructorCourseTopicsController(IInstructorCourseTopicsService topicsService)
    {
        _topicsService = topicsService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(InstructorCourseTopicsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCourseTopics(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken)
    {
        var result = await _topicsService.GetCourseTopicsAsync(instructorId, courseId, cancellationToken);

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
