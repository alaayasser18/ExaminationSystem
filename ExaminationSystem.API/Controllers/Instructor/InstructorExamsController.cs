using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Instructor;

/// <summary>
/// Endpoints for instructor exam management (list, generate, view questions, update, delete).
/// </summary>
[ApiController]
[Route("api/instructor/{instructorId}")]
public sealed class InstructorExamsController : ControllerBase
{
    private readonly IInstructorExamsService _examsService;

    public InstructorExamsController(IInstructorExamsService examsService)
    {
        _examsService = examsService;
    }

    [HttpGet("courses/{courseId}/exams")]
    [ProducesResponseType(typeof(InstructorCourseExamsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCourseExams(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken)
    {
        var result = await _examsService.GetCourseExamsAsync(instructorId, courseId, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    [HttpPost("courses/{courseId}/exams")]
    [ProducesResponseType(typeof(GeneratedExamResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GenerateExam(
        int instructorId,
        int courseId,
        [FromBody] GenerateExamRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _examsService.GenerateExamAsync(instructorId, courseId, request, cancellationToken);
        return MapResult(result, data =>
            CreatedAtAction(nameof(GetExamQuestions), new { instructorId, examId = data.ExamId }, data));
    }

    [HttpGet("exams/{examId}/questions")]
    [ProducesResponseType(typeof(InstructorExamQuestionsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetExamQuestions(
        int instructorId,
        int examId,
        CancellationToken cancellationToken)
    {
        var result = await _examsService.GetExamQuestionsAsync(instructorId, examId, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    [HttpPut("exams/{examId}")]
    [ProducesResponseType(typeof(UpdatedExamResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateExam(
        int instructorId,
        int examId,
        [FromBody] UpdateExamRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _examsService.UpdateExamAsync(instructorId, examId, request, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    [HttpDelete("exams/{examId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteExam(
        int instructorId,
        int examId,
        CancellationToken cancellationToken)
    {
        var result = await _examsService.DeleteExamAsync(instructorId, examId, cancellationToken);
        return MapResult(result, _ => NoContent());
    }

    private IActionResult MapResult<T>(InstructorExamResult<T> result, Func<T, IActionResult> onSuccess) =>
        result.Status switch
        {
            InstructorExamStatus.Success => onSuccess(result.Data!),
            InstructorExamStatus.InvalidRequest => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid request",
                detail: result.ErrorMessage),
            InstructorExamStatus.Forbidden => Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Forbidden",
                detail: result.ErrorMessage),
            InstructorExamStatus.NotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Resource not found",
                detail: result.ErrorMessage),
            InstructorExamStatus.Conflict => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Conflict",
                detail: result.ErrorMessage),
            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error",
                detail: "An unexpected error occurred while processing your request.")
        };
}
