using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Instructor;

/// <summary>
/// Endpoints for reviewing a student's completed exam answers, model answers, and grades.
/// </summary>
[ApiController]
[Route("api/instructor/{instructorId}/exams/{examId}/students/{studentId}/answers")]
public sealed class InstructorStudentAnswersController : ControllerBase
{
    private readonly IInstructorStudentAnswersService _answersService;

    public InstructorStudentAnswersController(IInstructorStudentAnswersService answersService)
    {
        _answersService = answersService;
    }

    /// <summary>
    /// Retrieves the full question-by-question answer review for a student's completed exam attempt.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(InstructorStudentAnswersResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetStudentAnswers(
        int instructorId,
        int examId,
        int studentId,
        CancellationToken cancellationToken)
    {
        var result = await _answersService.GetStudentExamAnswersAsync(
            instructorId, examId, studentId, cancellationToken);

        return result.Status switch
        {
            InstructorStudentAnswersStatus.Success => Ok(result.Data),
            InstructorStudentAnswersStatus.InvalidRequest => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid request",
                detail: result.ErrorMessage),
            InstructorStudentAnswersStatus.Forbidden => Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Forbidden",
                detail: result.ErrorMessage),
            InstructorStudentAnswersStatus.NotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Resource not found",
                detail: result.ErrorMessage),
            InstructorStudentAnswersStatus.Conflict => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Exam attempt not completed",
                detail: result.ErrorMessage),
            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error",
                detail: "An unexpected error occurred while processing your request.")
        };
    }
}
