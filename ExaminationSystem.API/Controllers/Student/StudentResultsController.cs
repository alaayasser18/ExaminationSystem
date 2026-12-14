using ExaminationSystem.BLL.DTOs.Student.Responses;
using ExaminationSystem.BLL.Interfaces.Student;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Student;

/// <summary>
/// Endpoints for viewing a student's exam results history and detailed graded answer reviews.
/// </summary>
[Route("api/student/{studentId}")]
public sealed class StudentResultsController : StudentControllerBase
{
    private readonly IStudentResultsService _resultsService;

    public StudentResultsController(IStudentResultsService resultsService)
    {
        _resultsService = resultsService;
    }

    /// <summary>
    /// Retrieves all exam attempts and overall grade summary for the student.
    /// </summary>
    [HttpGet("results")]
    [ProducesResponseType(typeof(StudentResultsSummaryResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetResults(
        int studentId,
        CancellationToken cancellationToken)
    {
        var result = await _resultsService.GetResultsAsync(studentId, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    /// <summary>
    /// Retrieves question-by-question answer review and correct answers for a submitted and graded exam attempt.
    /// </summary>
    [HttpGet("exams/{examId}/result")]
    [ProducesResponseType(typeof(StudentExamResultDetailResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetExamResultDetail(
        int studentId,
        int examId,
        CancellationToken cancellationToken)
    {
        var result = await _resultsService.GetExamResultDetailAsync(studentId, examId, cancellationToken);
        return MapResult(result, data => Ok(data));
    }
}
