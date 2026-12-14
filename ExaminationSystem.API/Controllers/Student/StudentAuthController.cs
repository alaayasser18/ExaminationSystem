using ExaminationSystem.BLL.DTOs.Student.Requests;
using ExaminationSystem.BLL.DTOs.Student.Responses;
using ExaminationSystem.BLL.Interfaces.Student;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Student;

/// <summary>
/// Student identification and profile endpoints (no password or JWT verification; academic demonstration only).
/// </summary>
[Route("api/student")]
public sealed class StudentAuthController : StudentControllerBase
{
    private readonly IStudentAuthService _studentAuthService;

    public StudentAuthController(IStudentAuthService studentAuthService)
    {
        _studentAuthService = studentAuthService;
    }

    /// <summary>
    /// Identifies a student using both required <c>studentId</c> and <c>studentName</c>.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(StudentProfileResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login(
        [FromBody] StudentLoginRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _studentAuthService.LoginAsync(request, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    /// <summary>
    /// Retrieves the student's profile along with enrolled course and exam progress summary counts.
    /// </summary>
    [HttpGet("{studentId}/profile")]
    [ProducesResponseType(typeof(StudentFullProfileResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetProfile(
        int studentId,
        CancellationToken cancellationToken)
    {
        var result = await _studentAuthService.GetProfileAsync(studentId, cancellationToken);
        return MapResult(result, data => Ok(data));
    }
}
