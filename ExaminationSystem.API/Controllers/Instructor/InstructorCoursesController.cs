using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Instructor;

/// <summary>
/// Endpoints for retrieving courses assigned to an instructor.
/// Relies on demonstration-only instructor identification and does not enforce authentication or authorization.
/// </summary>
[ApiController]
[Route("api/instructor")]
public sealed class InstructorCoursesController : ControllerBase
{
    private readonly IInstructorCourseService _instructorCourseService;

    public InstructorCoursesController(IInstructorCourseService instructorCourseService)
    {
        _instructorCourseService = instructorCourseService;
    }

    /// <summary>
    /// Retrieves all courses assigned to the specified instructor, including descriptions and distinct student counts.
    /// </summary>
    /// <param name="instructorId">The instructor identifier (must be a positive integer).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    /// HTTP 200 with the instructor's courses (empty array if none),
    /// HTTP 400 if <paramref name="instructorId"/> is invalid, or HTTP 404 if the instructor does not exist.
    /// </returns>
    [HttpGet("{instructorId}/courses")]
    [ProducesResponseType(typeof(IReadOnlyList<InstructorCourseResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCourses(
        int instructorId,
        CancellationToken cancellationToken)
    {
        var result = await _instructorCourseService.GetCoursesByInstructorIdAsync(instructorId, cancellationToken);

        return result.Status switch
        {
            InstructorCoursesStatus.Success => Ok(result.Courses),
            InstructorCoursesStatus.InvalidRequest => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid request",
                detail: result.ErrorMessage),
            InstructorCoursesStatus.NotFound => Problem(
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
