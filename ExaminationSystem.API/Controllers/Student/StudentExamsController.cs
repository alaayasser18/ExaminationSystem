using ExaminationSystem.BLL.DTOs.Student.Requests;
using ExaminationSystem.BLL.DTOs.Student.Responses;
using ExaminationSystem.BLL.Interfaces.Student;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ExaminationSystem.API.Controllers.Student;

/// <summary>
/// Endpoints for starting/entering an exam, saving/clearing answers, submitting, and grading.
/// </summary>
[Route("api/student")]
public sealed class StudentExamsController : StudentControllerBase
{
    private readonly IStudentExamsService _examsService;

    public StudentExamsController(IStudentExamsService examsService)
    {
        _examsService = examsService;
    }

    /// <summary>
    /// Starts a new exam attempt (or resumes an unexpired in-progress attempt) and returns questions without model answers.
    /// </summary>
    [HttpPost("{studentId}/exams/{examId}/start")]
    [ProducesResponseType(typeof(StudentExamSessionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> StartExam(
        int studentId,
        int examId,
        CancellationToken cancellationToken)
    {
        var result = await _examsService.StartOrResumeExamAsync(studentId, examId, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    /// <summary>
    /// Enters or resumes an exam using student name (plus optional studentId) and course code (plus optional examId).
    /// </summary>
    [HttpPost("exams/enter")]
    [ProducesResponseType(typeof(StudentExamSessionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EnterExam(
        [FromBody] StudentEnterExamRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _examsService.EnterExamAsync(request, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    /// <summary>
    /// Saves or updates a single draft answer during an active exam attempt.
    /// </summary>
    [HttpPut("{studentId}/exams/{examId}/answers/{questionId}")]
    [ProducesResponseType(typeof(SavedStudentAnswerResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SaveAnswer(
        int studentId,
        int examId,
        int questionId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SaveStudentAnswerRequestDto? request,
        CancellationToken cancellationToken)
    {
        var result = await _examsService.SaveAnswerAsync(studentId, examId, questionId, request, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    /// <summary>
    /// Deletes a saved draft answer before exam submission.
    /// </summary>
    [HttpDelete("{studentId}/exams/{examId}/answers/{questionId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteAnswer(
        int studentId,
        int examId,
        int questionId,
        CancellationToken cancellationToken)
    {
        var result = await _examsService.DeleteAnswerAsync(studentId, examId, questionId, cancellationToken);
        return MapResult(result, _ => NoContent());
    }

    /// <summary>
    /// Submits the student's exam answers (retaining omitted saved answers) and immediately runs automatic correction.
    /// </summary>
    [HttpPost("{studentId}/exams/{examId}/submit")]
    [ProducesResponseType(typeof(StudentExamSubmissionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SubmitExam(
        int studentId,
        int examId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SubmitExamRequestDto? request,
        CancellationToken cancellationToken)
    {
        var result = await _examsService.SubmitExamAsync(studentId, examId, request, cancellationToken);
        return MapResult(result, data => Ok(data));
    }

    /// <summary>
    /// Runs exam correction for an already-submitted exam attempt.
    /// </summary>
    [HttpPost("{studentId}/exams/{examId}/correct")]
    [ProducesResponseType(typeof(StudentExamSubmissionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CorrectExam(
        int studentId,
        int examId,
        CancellationToken cancellationToken)
    {
        var result = await _examsService.CorrectExamAsync(studentId, examId, cancellationToken);
        return MapResult(result, data => Ok(data));
    }
}
