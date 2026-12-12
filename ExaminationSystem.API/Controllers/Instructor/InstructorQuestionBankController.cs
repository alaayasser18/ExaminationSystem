using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Instructor;

/// <summary>
/// Endpoints for instructor question bank management (list, add, update, delete).
/// </summary>
[ApiController]
[Route("api/instructor/{instructorId}")]
public sealed class InstructorQuestionBankController : ControllerBase
{
    private readonly IInstructorQuestionBankService _questionBankService;

    public InstructorQuestionBankController(IInstructorQuestionBankService questionBankService)
    {
        _questionBankService = questionBankService;
    }

    [HttpGet("courses/{courseId}/questions")]
    [ProducesResponseType(typeof(InstructorCourseQuestionsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCourseQuestions(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken)
    {
        var result = await _questionBankService.GetCourseQuestionsAsync(instructorId, courseId, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    [HttpPost("courses/{courseId}/questions")]
    [ProducesResponseType(typeof(InstructorQuestionBankItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateQuestion(
        int instructorId,
        int courseId,
        [FromBody] UpsertQuestionRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _questionBankService.CreateQuestionAsync(instructorId, courseId, request, cancellationToken);
        return MapResult(result, data =>
            Created($"/api/instructor/{instructorId}/courses/{courseId}/questions", data));
    }

    [HttpPut("questions/{questionId}")]
    [ProducesResponseType(typeof(InstructorQuestionBankItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateQuestion(
        int instructorId,
        int questionId,
        [FromBody] UpsertQuestionRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _questionBankService.UpdateQuestionAsync(instructorId, questionId, request, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    [HttpDelete("questions/{questionId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteQuestion(
        int instructorId,
        int questionId,
        CancellationToken cancellationToken)
    {
        var result = await _questionBankService.DeleteQuestionAsync(instructorId, questionId, cancellationToken);
        return MapResult(result, _ => NoContent());
    }

    private IActionResult MapResult<T>(InstructorQuestionBankResult<T> result, Func<T, IActionResult> onSuccess) =>
        result.Status switch
        {
            InstructorQuestionBankStatus.Success => onSuccess(result.Data!),
            InstructorQuestionBankStatus.InvalidRequest => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid request",
                detail: result.ErrorMessage),
            InstructorQuestionBankStatus.Forbidden => Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Forbidden",
                detail: result.ErrorMessage),
            InstructorQuestionBankStatus.NotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Resource not found",
                detail: result.ErrorMessage),
            InstructorQuestionBankStatus.Conflict => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Conflict",
                detail: result.ErrorMessage),
            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error",
                detail: "An unexpected error occurred while processing your request.")
        };
}
