using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.BLL.Services.Instructor;

/// <summary>
/// Business service for instructor question bank management (list, add, update, delete).
/// </summary>
public sealed class InstructorQuestionBankService : IInstructorQuestionBankService
{
    private const int MaxQuestionTextLength = 500;
    private const int MaxChoiceTextLength = 300;
    private const int RequiredMcqChoiceCount = 4;

    private readonly IInstructorQuestionBankRepository _questionBankRepository;

    public InstructorQuestionBankService(IInstructorQuestionBankRepository questionBankRepository)
    {
        _questionBankRepository = questionBankRepository;
    }

    /// <inheritdoc />
    public async Task<InstructorQuestionBankResult<InstructorCourseQuestionsResponseDto>> GetCourseQuestionsAsync(
        int instructorId, int courseId, CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || courseId <= 0)
        {
            return InstructorQuestionBankResult<InstructorCourseQuestionsResponseDto>.InvalidRequest(
                "InstructorId and CourseId must be positive integers.");
        }

        var queryResult = await _questionBankRepository.GetCourseQuestionsAsync(instructorId, courseId, cancellationToken);
        if (queryResult.Status != QuestionBankQueryStatus.Success || queryResult.Data is null)
        {
            return MapFailure<InstructorCourseQuestionsResponseDto>(queryResult.Status, queryResult.ErrorMessage);
        }

        var items = queryResult.Data.Questions
            .OrderBy(q => q.QuestionID)
            .Select(MapItemToDto)
            .ToList();

        return InstructorQuestionBankResult<InstructorCourseQuestionsResponseDto>.Success(
            new InstructorCourseQuestionsResponseDto
            {
                CourseId = queryResult.Data.CourseID,
                TotalQuestions = items.Count,
                McqCount = items.Count(q => string.Equals(q.QuestionType, "MCQ", StringComparison.OrdinalIgnoreCase)),
                TfCount = items.Count(q => string.Equals(q.QuestionType, "TF", StringComparison.OrdinalIgnoreCase)),
                Questions = items
            });
    }

    /// <inheritdoc />
    public async Task<InstructorQuestionBankResult<InstructorQuestionBankItemDto>> CreateQuestionAsync(
        int instructorId, int courseId, UpsertQuestionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || courseId <= 0)
        {
            return InstructorQuestionBankResult<InstructorQuestionBankItemDto>.InvalidRequest(
                "InstructorId and CourseId must be positive integers.");
        }

        var validation = ValidateAndNormalizeUpsertRequest(request);
        if (validation.Error is not null)
        {
            return InstructorQuestionBankResult<InstructorQuestionBankItemDto>.InvalidRequest(validation.Error);
        }

        var queryResult = await _questionBankRepository.CreateQuestionAsync(
            instructorId,
            courseId,
            validation.QuestionText!,
            validation.QuestionType!,
            validation.ModelAnswer!,
            validation.Choices!,
            cancellationToken);

        if (queryResult.Status != QuestionBankQueryStatus.Success || queryResult.Data is null)
        {
            return MapFailure<InstructorQuestionBankItemDto>(queryResult.Status, queryResult.ErrorMessage);
        }

        return InstructorQuestionBankResult<InstructorQuestionBankItemDto>.Success(MapItemToDto(queryResult.Data));
    }

    /// <inheritdoc />
    public async Task<InstructorQuestionBankResult<InstructorQuestionBankItemDto>> UpdateQuestionAsync(
        int instructorId, int questionId, UpsertQuestionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || questionId <= 0)
        {
            return InstructorQuestionBankResult<InstructorQuestionBankItemDto>.InvalidRequest(
                "InstructorId and QuestionId must be positive integers.");
        }

        var validation = ValidateAndNormalizeUpsertRequest(request);
        if (validation.Error is not null)
        {
            return InstructorQuestionBankResult<InstructorQuestionBankItemDto>.InvalidRequest(validation.Error);
        }

        var queryResult = await _questionBankRepository.UpdateQuestionAsync(
            instructorId,
            questionId,
            validation.QuestionText!,
            validation.QuestionType!,
            validation.ModelAnswer!,
            validation.Choices!,
            cancellationToken);

        if (queryResult.Status != QuestionBankQueryStatus.Success || queryResult.Data is null)
        {
            return MapFailure<InstructorQuestionBankItemDto>(queryResult.Status, queryResult.ErrorMessage);
        }

        return InstructorQuestionBankResult<InstructorQuestionBankItemDto>.Success(MapItemToDto(queryResult.Data));
    }

    /// <inheritdoc />
    public async Task<InstructorQuestionBankResult<bool>> DeleteQuestionAsync(
        int instructorId, int questionId, CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || questionId <= 0)
        {
            return InstructorQuestionBankResult<bool>.InvalidRequest(
                "InstructorId and QuestionId must be positive integers.");
        }

        var queryResult = await _questionBankRepository.DeleteQuestionAsync(instructorId, questionId, cancellationToken);
        if (queryResult.Status != QuestionBankQueryStatus.Success)
        {
            return MapFailure<bool>(queryResult.Status, queryResult.ErrorMessage);
        }

        return InstructorQuestionBankResult<bool>.Success(true);
    }

    public static InstructorQuestionBankItemDto MapItemToDto(InstructorCourseQuestionItem item)
    {
        var canonicalType = item.QuestionType.Trim().ToUpperInvariant();
        var normalizedCorrect = InstructorStudentAnswersService.NormalizeAnswer(canonicalType, item.ModelAnswer)
            ?? throw new InvalidOperationException($"QuestionID {item.QuestionID} has an empty ModelAnswer.");

        List<InstructorExamChoiceDto> choices;
        string correctText;

        if (canonicalType == "TF")
        {
            choices =
            [
                new() { Value = "True", Text = "True", IsCorrect = string.Equals(normalizedCorrect, "True", StringComparison.OrdinalIgnoreCase) },
                new() { Value = "False", Text = "False", IsCorrect = string.Equals(normalizedCorrect, "False", StringComparison.OrdinalIgnoreCase) }
            ];
            correctText = normalizedCorrect;
        }
        else
        {
            choices = item.Choices.Select(c => new InstructorExamChoiceDto
            {
                Value = c.Value,
                Text = c.Text,
                IsCorrect = string.Equals(normalizedCorrect, c.Value, StringComparison.OrdinalIgnoreCase)
            }).ToList();

            correctText = choices.FirstOrDefault(c => c.IsCorrect)?.Text ?? string.Empty;
        }

        return new InstructorQuestionBankItemDto
        {
            QuestionId = item.QuestionID,
            QuestionText = item.QuestionText,
            QuestionType = canonicalType,
            CorrectAnswer = normalizedCorrect,
            CorrectAnswerText = correctText,
            Choices = choices,
            IsUsedInExam = item.IsUsedInExam,
            CanEdit = !item.IsUsedInExam,
            CanDelete = !item.IsUsedInExam
        };
    }

    private static (string? Error, string? QuestionText, string? QuestionType, string? ModelAnswer, List<(byte ChoiceId, string ChoiceText)>? Choices)
        ValidateAndNormalizeUpsertRequest(UpsertQuestionRequestDto? request)
    {
        if (request is null)
        {
            return ("Request body is required.", null, null, null, null);
        }

        if (string.IsNullOrWhiteSpace(request.QuestionText))
        {
            return ("QuestionText is required and cannot be empty or whitespace.", null, null, null, null);
        }

        var trimmedText = request.QuestionText.Trim();
        if (trimmedText.Length > MaxQuestionTextLength)
        {
            return ($"QuestionText must not exceed {MaxQuestionTextLength} characters after trimming.", null, null, null, null);
        }

        if (string.IsNullOrWhiteSpace(request.QuestionType))
        {
            return ("QuestionType is required and must be MCQ or TF.", null, null, null, null);
        }

        var canonicalType = request.QuestionType.Trim().ToUpperInvariant();
        if (canonicalType is not ("MCQ" or "TF"))
        {
            return ("QuestionType must be MCQ or TF.", null, null, null, null);
        }

        var normalizedAnswer = InstructorStudentAnswersService.NormalizeAnswer(canonicalType, request.CorrectAnswer);
        if (normalizedAnswer is null)
        {
            return ("CorrectAnswer is required.", null, null, null, null);
        }

        if (canonicalType == "TF")
        {
            if (request.Choices is { Count: > 0 })
            {
                return ("TF questions must not include custom MCQ choices.", null, null, null, null);
            }

            if (normalizedAnswer is not ("True" or "False"))
            {
                return ("For TF questions, CorrectAnswer must be True or False.", null, null, null, null);
            }

            return (null, trimmedText, canonicalType, normalizedAnswer, []);
        }

        // MCQ validation
        if (normalizedAnswer is not ("1" or "2" or "3" or "4"))
        {
            return ("For MCQ questions, CorrectAnswer must be 1, 2, 3, or 4.", null, null, null, null);
        }

        if (request.Choices is null || request.Choices.Count != RequiredMcqChoiceCount)
        {
            return ($"MCQ questions must have exactly {RequiredMcqChoiceCount} choices (values 1 to 4).", null, null, null, null);
        }

        var seenIds = new HashSet<byte>();
        var seenTexts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var normalizedChoices = new List<(byte ChoiceId, string ChoiceText)>(RequiredMcqChoiceCount);

        foreach (var choice in request.Choices)
        {
            if (choice is null || !byte.TryParse(choice.Value?.Trim(), out var choiceId) || choiceId is < 1 or > 4)
            {
                return ("Each MCQ choice must have a valid value of 1, 2, 3, or 4.", null, null, null, null);
            }

            if (!seenIds.Add(choiceId))
            {
                return ("Duplicate MCQ choice values are not allowed; values 1, 2, 3, and 4 must each appear once.", null, null, null, null);
            }

            if (string.IsNullOrWhiteSpace(choice.Text))
            {
                return ("Each MCQ choice must have non-blank text.", null, null, null, null);
            }

            var trimmedChoiceText = choice.Text.Trim();
            if (trimmedChoiceText.Length > MaxChoiceTextLength)
            {
                return ($"Choice text must not exceed {MaxChoiceTextLength} characters after trimming.", null, null, null, null);
            }

            if (!seenTexts.Add(trimmedChoiceText))
            {
                return ("Duplicate MCQ choice texts are not allowed.", null, null, null, null);
            }

            normalizedChoices.Add((choiceId, trimmedChoiceText));
        }

        normalizedChoices.Sort((a, b) => a.ChoiceId.CompareTo(b.ChoiceId));
        return (null, trimmedText, canonicalType, normalizedAnswer, normalizedChoices);
    }

    private static InstructorQuestionBankResult<T> MapFailure<T>(QuestionBankQueryStatus status, string? errorMessage)
    {
        var msg = errorMessage ?? "Unable to process question bank request.";
        return status switch
        {
            QuestionBankQueryStatus.InvalidInput => InstructorQuestionBankResult<T>.InvalidRequest(msg),
            QuestionBankQueryStatus.Forbidden => InstructorQuestionBankResult<T>.Forbidden(msg),
            QuestionBankQueryStatus.NotFound => InstructorQuestionBankResult<T>.NotFound(msg),
            QuestionBankQueryStatus.Conflict => InstructorQuestionBankResult<T>.Conflict(msg),
            _ => throw new InvalidOperationException($"Unexpected question bank query status: {status}")
        };
    }
}
