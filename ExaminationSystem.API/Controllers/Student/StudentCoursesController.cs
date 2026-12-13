using ExaminationSystem.BLL.DTOs.Student.Responses;
using ExaminationSystem.BLL.Interfaces.Student;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Student;

/// <summary>
/// Endpoints for retrieving a student's enrolled courses, course topics, and available exams.
/// </summary>
[Route("api/student/{studentId}/courses")]
public sealed class StudentCoursesController : StudentControllerBase
{
    private readonly IStudentCoursesService _coursesService;

    public StudentCoursesController(IStudentCoursesService coursesService)
    {
        _coursesService = coursesService;
    }

    /// <summary>
    /// Retrieves all courses in which the student is enrolled.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StudentCourseResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCourses(
        int studentId,
        CancellationToken cancellationToken)
    {
        var result = await _coursesService.GetCoursesAsync(studentId, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    /// <summary>
    /// Retrieves all topics covered by an enrolled course.
    /// </summary>
    [HttpGet("{courseId}/topics")]
    [ProducesResponseType(typeof(StudentCourseTopicsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCourseTopics(
        int studentId,
        int courseId,
        CancellationToken cancellationToken)
    {
        var result = await _coursesService.GetCourseTopicsAsync(studentId, courseId, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    /// <summary>
    /// Retrieves all exams in an enrolled course along with the student's attempt status and action flags.
    /// </summary>
    [HttpGet("{courseId}/exams")]
    [ProducesResponseType(typeof(StudentCourseExamsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCourseExams(
        int studentId,
        int courseId,
        CancellationToken cancellationToken)
    {
        var result = await _coursesService.GetCourseExamsAsync(studentId, courseId, cancellationToken);
        return MapResult(result, data => Ok(data));
    }
}
