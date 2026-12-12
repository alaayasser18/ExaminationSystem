using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.BLL.Services.Instructor;

/// <summary>
/// Business service for instructor exam management (list, generate, view questions, update, delete).
/// </summary>
public sealed class InstructorExamsService : IInstructorExamsService
{
    private const int RequiredMcqCount = 6;
    private const int RequiredTfCount = 4;
    private const int DefaultDurationMinutes = 60;
    private const int MaxTitleLength = 150;

    private readonly IInstructorExamsRepository _examsRepository;

    public InstructorExamsService(IInstructorExamsRepository examsRepository)
    {
        _examsRepository = examsRepository;
    }

    /// <inheritdoc />
    public async Task<InstructorExamResult<InstructorCourseExamsResponseDto>> GetCourseExamsAsync(
        int instructorId, int courseId, CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || courseId <= 0)
        {
            return InstructorExamResult<InstructorCourseExamsResponseDto>.InvalidRequest(
                "InstructorId and CourseId must be positive integers.");
        }

        var queryResult = await _examsRepository.GetCourseExamsAsync(instructorId, courseId, cancellationToken);
        if (queryResult.Status != InstructorExamQueryStatus.Success || queryResult.Data is null)
        {
            return MapFailure<InstructorCourseExamsResponseDto>(queryResult.Status, queryResult.ErrorMessage);
        }

        var data = queryResult.Data;
        var dto = new InstructorCourseExamsResponseDto
        {
            CourseId = data.CourseID,
            AvailableMcqCount = data.AvailableMcqCount,
            AvailableTfCount = data.AvailableTfCount,
            Exams = data.Exams.Select(e => new InstructorExamSummaryDto
            {
                ExamId = e.ExamID,
                Title = e.Title,
                ExamDate = e.ExamDate,
                Duration = e.Duration,
                AttemptsCount = e.AttemptsCount,
                CanEdit = e.AttemptsCount == 0,
                CanDelete = e.AttemptsCount == 0
            }).ToList()
        };

        return InstructorExamResult<InstructorCourseExamsResponseDto>.Success(dto);
    }

    /// <inheritdoc />
    public async Task<InstructorExamResult<GeneratedExamResponseDto>> GenerateExamAsync(
        int instructorId, int courseId, GenerateExamRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || courseId <= 0)
        {
            return InstructorExamResult<GeneratedExamResponseDto>.InvalidRequest(
                "InstructorId and CourseId must be positive integers.");
        }

        if (request is null)
        {
            return InstructorExamResult<GeneratedExamResponseDto>.InvalidRequest("Request body is required.");
        }

        var trimmedTitle = string.IsNullOrWhiteSpace(request.Title) ? null : request.Title.Trim();
        if (trimmedTitle is not null && trimmedTitle.Length > MaxTitleLength)
        {
            return InstructorExamResult<GeneratedExamResponseDto>.InvalidRequest(
                $"Title must not exceed {MaxTitleLength} characters after trimming.");
        }

        var duration = request.Duration ?? DefaultDurationMinutes;
        if (duration <= 0)
        {
            return InstructorExamResult<GeneratedExamResponseDto>.InvalidRequest(
                "Duration must be greater than zero.");
        }

        var mcqCount = request.McqCount ?? RequiredMcqCount;
        var tfCount = request.TfCount ?? RequiredTfCount;
        if (mcqCount != RequiredMcqCount || tfCount != RequiredTfCount)
        {
            return InstructorExamResult<GeneratedExamResponseDto>.InvalidRequest(
                $"Exam generation requires exactly {RequiredMcqCount} MCQ and {RequiredTfCount} TF questions.");
        }

        var queryResult = await _examsRepository.GenerateExamAsync(
            instructorId, courseId, trimmedTitle, duration, mcqCount, tfCount, cancellationToken);

        if (queryResult.Status != InstructorExamQueryStatus.Success || queryResult.Data is null)
        {
            return MapFailure<GeneratedExamResponseDto>(queryResult.Status, queryResult.ErrorMessage);
        }

        var g = queryResult.Data;
        return InstructorExamResult<GeneratedExamResponseDto>.Success(new GeneratedExamResponseDto
        {
            ExamId = g.ExamID,
            Title = g.Title,
            ExamDate = g.ExamDate,
            Duration = g.Duration,
            CourseId = g.CourseID,
            CourseName = g.CourseName,
            QuestionsCount = g.QuestionsCount
        });
    }

    /// <inheritdoc />
    public async Task<InstructorExamResult<InstructorExamQuestionsResponseDto>> GetExamQuestionsAsync(
        int instructorId, int examId, CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || examId <= 0)
        {
            return InstructorExamResult<InstructorExamQuestionsResponseDto>.InvalidRequest(
                "InstructorId and ExamId must be positive integers.");
        }

        var queryResult = await _examsRepository.GetExamQuestionsAsync(instructorId, examId, cancellationToken);
        if (queryResult.Status != InstructorExamQueryStatus.Success || queryResult.Data is null)
        {
            return MapFailure<InstructorExamQuestionsResponseDto>(queryResult.Status, queryResult.ErrorMessage);
        }

        return InstructorExamResult<InstructorExamQuestionsResponseDto>.Success(
            BuildExamQuestionsResponse(queryResult.Data));
    }

    /// <inheritdoc />
    public async Task<InstructorExamResult<UpdatedExamResponseDto>> UpdateExamAsync(
        int instructorId, int examId, UpdateExamRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || examId <= 0)
        {
            return InstructorExamResult<UpdatedExamResponseDto>.InvalidRequest(
                "InstructorId and ExamId must be positive integers.");
        }

        if (request is null || string.IsNullOrWhiteSpace(request.Title))
        {
            return InstructorExamResult<UpdatedExamResponseDto>.InvalidRequest("Title is required.");
        }

        var trimmedTitle = request.Title.Trim();
        if (trimmedTitle.Length > MaxTitleLength)
        {
            return InstructorExamResult<UpdatedExamResponseDto>.InvalidRequest(
                $"Title must not exceed {MaxTitleLength} characters after trimming.");
        }

        if (!request.Duration.HasValue || request.Duration.Value <= 0)
        {
            return InstructorExamResult<UpdatedExamResponseDto>.InvalidRequest(
                "Duration must be greater than zero.");
        }

        var queryResult = await _examsRepository.UpdateExamAsync(
            instructorId, examId, trimmedTitle, request.Duration.Value, cancellationToken);

        if (queryResult.Status != InstructorExamQueryStatus.Success || queryResult.Data is null)
        {
            return MapFailure<UpdatedExamResponseDto>(queryResult.Status, queryResult.ErrorMessage);
        }

        var u = queryResult.Data;
        return InstructorExamResult<UpdatedExamResponseDto>.Success(new UpdatedExamResponseDto
        {
            ExamId = u.ExamID,
            Title = u.Title,
            ExamDate = u.ExamDate,
            Duration = u.Duration,
            CourseId = u.CourseID,
            CourseName = u.CourseName
        });
    }

    /// <inheritdoc />
    public async Task<InstructorExamResult<bool>> DeleteExamAsync(
        int instructorId, int examId, CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || examId <= 0)
        {
            return InstructorExamResult<bool>.InvalidRequest(
                "InstructorId and ExamId must be positive integers.");
        }

        var queryResult = await _examsRepository.DeleteExamAsync(instructorId, examId, cancellationToken);
        if (queryResult.Status != InstructorExamQueryStatus.Success)
        {
            return MapFailure<bool>(queryResult.Status, queryResult.ErrorMessage);
        }

        return InstructorExamResult<bool>.Success(true);
    }

    /// <summary>
    /// Maps exam questions, normalizes answers/choices, and calculates per-question performance percentages.
    /// </summary>
    public static InstructorExamQuestionsResponseDto BuildExamQuestionsResponse(ExamQuestionsDataset dataset)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        var exam = dataset.Exam;
        var gradedAttempts = dataset.GradedAttemptsCount;

        var mappedQuestions = new List<InstructorExamQuestionItemDto>(dataset.Questions.Count);
        foreach (var q in dataset.Questions)
        {
            var canonicalType = q.QuestionType.Trim();
            var normalizedModelAnswer = InstructorStudentAnswersService.NormalizeAnswer(canonicalType, q.ModelAnswer)
                ?? throw new InvalidOperationException($"QuestionID {q.QuestionID} has an empty ModelAnswer.");

            var choices = string.Equals(canonicalType, "TF", StringComparison.OrdinalIgnoreCase)
                ? new List<InstructorExamChoiceDto>
                {
                    new() { Value = "True", Text = "True", IsCorrect = string.Equals(normalizedModelAnswer, "True", StringComparison.OrdinalIgnoreCase) },
                    new() { Value = "False", Text = "False", IsCorrect = string.Equals(normalizedModelAnswer, "False", StringComparison.OrdinalIgnoreCase) }
                }
                : q.Choices.Select(c => new InstructorExamChoiceDto
                {
                    Value = c.Value,
                    Text = c.Text,
                    IsCorrect = string.Equals(normalizedModelAnswer, c.Value, StringComparison.OrdinalIgnoreCase)
                }).ToList();

            decimal? percentage = gradedAttempts == 0
                ? null
                : Math.Round((decimal)q.CorrectAnswersCount / gradedAttempts * 100m, 2, MidpointRounding.AwayFromZero);

            mappedQuestions.Add(new InstructorExamQuestionItemDto
            {
                QuestionNumber = q.QuestionNumber,
                QuestionId = q.QuestionID,
                QuestionText = q.QuestionText,
                QuestionType = canonicalType,
                CorrectAnswer = normalizedModelAnswer,
                GradedAttemptsCount = gradedAttempts,
                CorrectAnswersCount = q.CorrectAnswersCount,
                CorrectPercentage = percentage,
                Choices = choices
            });
        }

        return new InstructorExamQuestionsResponseDto
        {
            ExamId = exam.ExamID,
            Title = exam.Title,
            ExamDate = exam.ExamDate,
            Duration = exam.Duration,
            CourseId = exam.CourseID,
            CourseName = exam.CourseName,
            TotalQuestions = mappedQuestions.Count,
            GradedAttemptsCount = gradedAttempts,
            Questions = mappedQuestions
        };
    }

    private static InstructorExamResult<T> MapFailure<T>(InstructorExamQueryStatus status, string? errorMessage)
    {
        var msg = errorMessage ?? "Unable to process exam management request.";
        return status switch
        {
            InstructorExamQueryStatus.InvalidInput => InstructorExamResult<T>.InvalidRequest(msg),
            InstructorExamQueryStatus.Forbidden => InstructorExamResult<T>.Forbidden(msg),
            InstructorExamQueryStatus.NotFound => InstructorExamResult<T>.NotFound(msg),
            InstructorExamQueryStatus.Conflict => InstructorExamResult<T>.Conflict(msg),
            _ => throw new InvalidOperationException($"Unexpected exam query status: {status}")
        };
    }
}
