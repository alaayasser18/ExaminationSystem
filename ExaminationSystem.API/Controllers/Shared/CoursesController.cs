using ExaminationSystem.BLL.DTOs.Shared.Responses;
using ExaminationSystem.BLL.Interfaces.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Shared;

/// <summary>
/// Shared endpoints for querying courses.
/// Temporary development smoke-test endpoint prior to Authentication and Authorization setup.
/// </summary>
[ApiController]
[Route("api/courses")]
public sealed class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    /// <summary>
    /// Retrieves all courses from the ExaminationSystem database.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>A list of courses.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CourseResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<CourseResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var courses = await _courseService.GetAllAsync(cancellationToken);
        return Ok(courses);
    }
}
