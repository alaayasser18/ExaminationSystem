using ExaminationSystem.BLL.DTOs.Student.Responses;
using ExaminationSystem.BLL.Interfaces.Student;
using ExaminationSystem.DAL.Interfaces.Student;
using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.BLL.Services.Student;

/// <summary>
/// Business service for retrieving student exam results and completed answer reviews.
/// </summary>
public sealed class StudentResultsService : IStudentResultsService
{
    private readonly IStudentResultsRepository _resultsRepository;

    public StudentResultsService(IStudentResultsRepository resultsRepository)
    {
        _resultsRepository = resultsRepository;
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<StudentResultsSummaryResponseDto>> GetResultsAsync(
        int studentId,
        CancellationToken cancellationToken = default)
    {
        if (studentId <= 0)
        {
            return StudentServiceResult<StudentResultsSummaryResponseDto>.InvalidRequest(
                "StudentId must be a positive integer.");
        }

        var queryResult = await _resultsRepository.GetStudentResultsAsync(studentId, cancellationToken);
        if (queryResult.Status != StudentQueryStatus.Success || queryResult.Data is null)
        {
            return StudentServiceHelpers.MapFailure<StudentResultsSummaryResponseDto>(
                queryResult.Status, queryResult.ErrorMessage);
        }

        var now = DateTime.Now;
        var items = new List<StudentExamResultItemDto>(queryResult.Data.Count);
        int completed = 0;
        int passed = 0;
        int failed = 0;
        decimal scoreSum = 0m;

        foreach (var attempt in queryResult.Data)
        {
            string status;
            string? result = null;
            bool canViewReview = false;

            if (!attempt.SubmitTime.HasValue)
            {
                var expiresAt = attempt.StartTime.AddMinutes(attempt.Duration);
                status = attempt.Duration > 0 && now > expiresAt ? "Expired" : "InProgress";
            }
            else if (!attempt.Score.HasValue)
            {
                status = "Submitted";
            }
            else
            {
                status = "Completed";
                result = StudentServiceHelpers.GetPassFailResult(attempt.Score.Value);
                canViewReview = true;
                completed++;
                scoreSum += attempt.Score.Value;
                if (attempt.Score.Value >= StudentServiceHelpers.PassMark)
                {
                    passed++;
                }
                else
                {
                    failed++;
                }
            }

            items.Add(new StudentExamResultItemDto
            {
                ExamId = attempt.ExamID,
                ExamTitle = attempt.ExamTitle,
                CourseId = attempt.CourseID,
                CourseName = attempt.CourseName,
                ExamDate = attempt.ExamDate,
                Duration = attempt.Duration,
                StartTime = attempt.StartTime,
                SubmitTime = attempt.SubmitTime,
                Score = attempt.Score,
                Status = status,
                Result = result,
                CanViewReview = canViewReview
            });
        }

        decimal? avgScore = completed == 0
            ? null
            : Math.Round(scoreSum / completed, 2, MidpointRounding.AwayFromZero);

        return StudentServiceResult<StudentResultsSummaryResponseDto>.Success(new StudentResultsSummaryResponseDto
        {
            StudentId = studentId,
            TotalAttempts = items.Count,
            CompletedExams = completed,
            PassedExams = passed,
            FailedExams = failed,
            AverageScore = avgScore,
            PassMark = StudentServiceHelpers.PassMark,
            Results = items
        });
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<StudentExamResultDetailResponseDto>> GetExamResultDetailAsync(
        int studentId,
        int examId,
        CancellationToken cancellationToken = default)
    {
        if (studentId <= 0 || examId <= 0)
        {
            return StudentServiceResult<StudentExamResultDetailResponseDto>.InvalidRequest(
                "StudentId and ExamId must be positive integers.");
        }

        var queryResult = await _resultsRepository.GetStudentExamResultDetailAsync(studentId, examId, cancellationToken);
        if (queryResult.Status != StudentQueryStatus.Success || queryResult.Data is null)
        {
            return StudentServiceHelpers.MapFailure<StudentExamResultDetailResponseDto>(
                queryResult.Status, queryResult.ErrorMessage);
        }

        var dataset = queryResult.Data;
        var attempt = dataset.Attempt;
        if (!attempt.SubmitTime.HasValue || !attempt.Score.HasValue)
        {
            return StudentServiceResult<StudentExamResultDetailResponseDto>.Conflict(
                "Exam result is only available after submission and grading.");
        }

        int correctCount = 0;
        int incorrectCount = 0;
        int unansweredCount = 0;
        var mappedQuestions = new List<StudentQuestionReviewDto>(dataset.Questions.Count);

        foreach (var q in dataset.Questions)
        {
            var canonicalType = q.QuestionType.Trim();
            var normalizedModel = StudentServiceHelpers.NormalizeAnswer(canonicalType, q.ModelAnswer)
                ?? throw new InvalidOperationException($"QuestionID {q.QuestionID} has an empty ModelAnswer.");
            var normalizedStudent = StudentServiceHelpers.NormalizeAnswer(canonicalType, q.StudentAnswer);

            string status;
            bool isCorrect;
            if (normalizedStudent is null)
            {
                status = "Unanswered";
                isCorrect = false;
                unansweredCount++;
            }
            else if (q.Grade == 1)
            {
                status = "Correct";
                isCorrect = true;
                correctCount++;
            }
            else
            {
                status = "Incorrect";
                isCorrect = false;
                incorrectCount++;
            }

            var choices = BuildReviewChoices(canonicalType, q.Choices, normalizedModel, normalizedStudent);

            mappedQuestions.Add(new StudentQuestionReviewDto
            {
                QuestionNumber = q.QuestionNumber,
                QuestionId = q.QuestionID,
                QuestionText = q.QuestionText,
                QuestionType = canonicalType,
                StudentAnswer = normalizedStudent,
                CorrectAnswer = normalizedModel,
                Grade = q.Grade,
                IsCorrect = isCorrect,
                Status = status,
                Choices = choices
            });
        }

        var score = attempt.Score.Value;
        return StudentServiceResult<StudentExamResultDetailResponseDto>.Success(new StudentExamResultDetailResponseDto
        {
            StudentId = attempt.StudentID,
            StudentName = attempt.StudentName,
            ExamId = attempt.ExamID,
            ExamTitle = attempt.ExamTitle,
            CourseId = attempt.CourseID,
            CourseName = attempt.CourseName,
            StartTime = attempt.StartTime,
            SubmitTime = attempt.SubmitTime.Value,
            Score = score,
            PassMark = StudentServiceHelpers.PassMark,
            Result = StudentServiceHelpers.GetPassFailResult(score),
            Passed = score >= StudentServiceHelpers.PassMark,
            TotalQuestions = mappedQuestions.Count,
            CorrectAnswers = correctCount,
            IncorrectAnswers = incorrectCount,
            UnansweredQuestions = unansweredCount,
            Questions = mappedQuestions
        });
    }

    private static List<StudentChoiceReviewDto> BuildReviewChoices(
        string questionType,
        IReadOnlyList<StudentExamChoiceItem> storedChoices,
        string normalizedModelAnswer,
        string? normalizedStudentAnswer)
    {
        if (string.Equals(questionType, "TF", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                CreateReviewChoice("True", "True", normalizedModelAnswer, normalizedStudentAnswer),
                CreateReviewChoice("False", "False", normalizedModelAnswer, normalizedStudentAnswer)
            ];
        }

        return storedChoices
            .Select(c => CreateReviewChoice(c.Value, c.Text, normalizedModelAnswer, normalizedStudentAnswer))
            .ToList();
    }

    private static StudentChoiceReviewDto CreateReviewChoice(
        string value,
        string text,
        string normalizedModelAnswer,
        string? normalizedStudentAnswer) => new()
    {
        Value = value,
        Text = text,
        IsCorrect = string.Equals(normalizedModelAnswer, value, StringComparison.OrdinalIgnoreCase),
        IsSelected = normalizedStudentAnswer is not null &&
                     string.Equals(normalizedStudentAnswer, value, StringComparison.OrdinalIgnoreCase)
    };
}
