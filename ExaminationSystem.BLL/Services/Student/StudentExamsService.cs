using System.Text.Json;
using ExaminationSystem.BLL.DTOs.Student.Requests;
using ExaminationSystem.BLL.DTOs.Student.Responses;
using ExaminationSystem.BLL.Interfaces.Student;
using ExaminationSystem.DAL.Interfaces.Student;

namespace ExaminationSystem.BLL.Services.Student;

/// <summary>
/// Business service for taking, saving, submitting, and grading student exams.
/// </summary>
public sealed class StudentExamsService : IStudentExamsService
{
    private const int MaxStudentNameLength = 100;
    private readonly IStudentExamsRepository _examsRepository;

    public StudentExamsService(IStudentExamsRepository examsRepository)
    {
        _examsRepository = examsRepository;
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<StudentExamSessionResponseDto>> StartOrResumeExamAsync(
        int studentId,
        int examId,
        CancellationToken cancellationToken = default)
    {
        if (studentId <= 0 || examId <= 0)
        {
            return StudentServiceResult<StudentExamSessionResponseDto>.InvalidRequest(
                "StudentId and ExamId must be positive integers.");
        }

        var queryResult = await _examsRepository.StartOrResumeExamAsync(studentId, examId, cancellationToken);
        if (queryResult.Status != StudentQueryStatus.Success || queryResult.Data is null)
        {
            return StudentServiceHelpers.MapFailure<StudentExamSessionResponseDto>(
                queryResult.Status, queryResult.ErrorMessage);
        }

        return StudentServiceResult<StudentExamSessionResponseDto>.Success(
            StudentServiceHelpers.BuildSessionResponse(queryResult.Data));
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<StudentExamSessionResponseDto>> EnterExamAsync(
        StudentEnterExamRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return StudentServiceResult<StudentExamSessionResponseDto>.InvalidRequest("Request body is required.");
        }

        if (request.StudentId.HasValue && request.StudentId.Value <= 0)
        {
            return StudentServiceResult<StudentExamSessionResponseDto>.InvalidRequest(
                "StudentId must be a positive integer when provided.");
        }

        if (string.IsNullOrWhiteSpace(request.StudentName))
        {
            return StudentServiceResult<StudentExamSessionResponseDto>.InvalidRequest(
                "StudentName is required and cannot be empty or whitespace.");
        }

        var trimmedName = request.StudentName.Trim();
        if (trimmedName.Length > MaxStudentNameLength)
        {
            return StudentServiceResult<StudentExamSessionResponseDto>.InvalidRequest(
                $"StudentName must not exceed {MaxStudentNameLength} characters after trimming.");
        }

        if (!request.CourseId.HasValue || request.CourseId.Value <= 0)
        {
            return StudentServiceResult<StudentExamSessionResponseDto>.InvalidRequest(
                "CourseId must be a positive integer.");
        }

        if (request.ExamId.HasValue && request.ExamId.Value <= 0)
        {
            return StudentServiceResult<StudentExamSessionResponseDto>.InvalidRequest(
                "ExamId must be a positive integer when provided.");
        }

        var queryResult = await _examsRepository.EnterExamByCourseAsync(
            request.StudentId, trimmedName, request.CourseId.Value, request.ExamId, cancellationToken);

        if (queryResult.Status != StudentQueryStatus.Success || queryResult.Data is null)
        {
            return StudentServiceHelpers.MapFailure<StudentExamSessionResponseDto>(
                queryResult.Status, queryResult.ErrorMessage);
        }

        return StudentServiceResult<StudentExamSessionResponseDto>.Success(
            StudentServiceHelpers.BuildSessionResponse(queryResult.Data));
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<SavedStudentAnswerResponseDto>> SaveAnswerAsync(
        int studentId,
        int examId,
        int questionId,
        SaveStudentAnswerRequestDto? request,
        CancellationToken cancellationToken = default)
    {
        if (studentId <= 0 || examId <= 0 || questionId <= 0)
        {
            return StudentServiceResult<SavedStudentAnswerResponseDto>.InvalidRequest(
                "StudentId, ExamId, and QuestionId must be positive integers.");
        }

        var normalizedInput = string.IsNullOrWhiteSpace(request?.StudentAnswer)
            ? null
            : request!.StudentAnswer!.Trim();

        if (normalizedInput is not null && normalizedInput.Length > 20)
        {
            return StudentServiceResult<SavedStudentAnswerResponseDto>.InvalidRequest(
                "StudentAnswer format is invalid.");
        }

        var queryResult = await _examsRepository.SaveAnswerAsync(
            studentId, examId, questionId, normalizedInput, cancellationToken);

        if (queryResult.Status != StudentQueryStatus.Success)
        {
            return StudentServiceHelpers.MapFailure<SavedStudentAnswerResponseDto>(
                queryResult.Status, queryResult.ErrorMessage);
        }

        return StudentServiceResult<SavedStudentAnswerResponseDto>.Success(new SavedStudentAnswerResponseDto
        {
            StudentId = studentId,
            ExamId = examId,
            QuestionId = questionId,
            StudentAnswer = StudentServiceHelpers.NormalizeSavedAnswerText(normalizedInput),
            Message = normalizedInput is null ? "Answer cleared successfully." : "Answer saved successfully."
        });
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<bool>> DeleteAnswerAsync(
        int studentId,
        int examId,
        int questionId,
        CancellationToken cancellationToken = default)
    {
        if (studentId <= 0 || examId <= 0 || questionId <= 0)
        {
            return StudentServiceResult<bool>.InvalidRequest(
                "StudentId, ExamId, and QuestionId must be positive integers.");
        }

        var queryResult = await _examsRepository.DeleteAnswerAsync(studentId, examId, questionId, cancellationToken);
        if (queryResult.Status != StudentQueryStatus.Success)
        {
            return StudentServiceHelpers.MapFailure<bool>(queryResult.Status, queryResult.ErrorMessage);
        }

        return StudentServiceResult<bool>.Success(true);
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<StudentExamSubmissionResponseDto>> SubmitExamAsync(
        int studentId,
        int examId,
        SubmitExamRequestDto? request,
        CancellationToken cancellationToken = default)
    {
        if (studentId <= 0 || examId <= 0)
        {
            return StudentServiceResult<StudentExamSubmissionResponseDto>.InvalidRequest(
                "StudentId and ExamId must be positive integers.");
        }

        var answers = request?.Answers ?? [];
        var seenQuestionIds = new HashSet<int>();
        var payloadItems = new List<StoredProcedureAnswerPayload>(answers.Count);

        foreach (var item in answers)
        {
            if (item is null || !item.QuestionId.HasValue || item.QuestionId.Value <= 0)
            {
                return StudentServiceResult<StudentExamSubmissionResponseDto>.InvalidRequest(
                    "Each submitted answer must specify a positive QuestionId.");
            }

            if (!seenQuestionIds.Add(item.QuestionId.Value))
            {
                return StudentServiceResult<StudentExamSubmissionResponseDto>.InvalidRequest(
                    $"Duplicate QuestionId {item.QuestionId.Value} in submitted answers.");
            }

            var normalizedAnswer = string.IsNullOrWhiteSpace(item.StudentAnswer)
                ? null
                : item.StudentAnswer.Trim();

            payloadItems.Add(new StoredProcedureAnswerPayload(item.QuestionId.Value, normalizedAnswer));
        }

        // sp_Submit_Exam_Answers expects PascalCase keys: QuestionID and StudentAnswer.
        var answersJson = JsonSerializer.Serialize(payloadItems);

        var queryResult = await _examsRepository.SubmitExamAsync(studentId, examId, answersJson, cancellationToken);
        if (queryResult.Status != StudentQueryStatus.Success || queryResult.Data is null)
        {
            return StudentServiceHelpers.MapFailure<StudentExamSubmissionResponseDto>(
                queryResult.Status, queryResult.ErrorMessage);
        }

        var summary = queryResult.Data;
        return StudentServiceResult<StudentExamSubmissionResponseDto>.Success(new StudentExamSubmissionResponseDto
        {
            Message = "Exam submitted and graded successfully.",
            StudentId = summary.StudentID,
            ExamId = summary.ExamID,
            SubmitTime = summary.SubmitTime,
            CorrectAnswers = summary.CorrectAnswers,
            TotalQuestions = summary.TotalQuestions,
            Score = summary.FinalScore,
            PassMark = StudentServiceHelpers.PassMark,
            Result = StudentServiceHelpers.GetPassFailResult(summary.FinalScore)
        });
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<StudentExamSubmissionResponseDto>> CorrectExamAsync(
        int studentId,
        int examId,
        CancellationToken cancellationToken = default)
    {
        if (studentId <= 0 || examId <= 0)
        {
            return StudentServiceResult<StudentExamSubmissionResponseDto>.InvalidRequest(
                "StudentId and ExamId must be positive integers.");
        }

        var queryResult = await _examsRepository.CorrectExamAsync(studentId, examId, cancellationToken);
        if (queryResult.Status != StudentQueryStatus.Success || queryResult.Data is null)
        {
            return StudentServiceHelpers.MapFailure<StudentExamSubmissionResponseDto>(
                queryResult.Status, queryResult.ErrorMessage);
        }

        var summary = queryResult.Data;
        return StudentServiceResult<StudentExamSubmissionResponseDto>.Success(new StudentExamSubmissionResponseDto
        {
            Message = "Exam graded successfully.",
            StudentId = summary.StudentID,
            ExamId = summary.ExamID,
            SubmitTime = summary.SubmitTime,
            CorrectAnswers = summary.CorrectAnswers,
            TotalQuestions = summary.TotalQuestions,
            Score = summary.FinalScore,
            PassMark = StudentServiceHelpers.PassMark,
            Result = StudentServiceHelpers.GetPassFailResult(summary.FinalScore)
        });
    }

    private sealed record StoredProcedureAnswerPayload(int QuestionID, string? StudentAnswer);
}
