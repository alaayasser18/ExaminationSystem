using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.BLL.Services.Instructor;

/// <summary>
/// Business service for mapping and validating a student's completed exam answer review.
/// </summary>
public sealed class InstructorStudentAnswersService : IInstructorStudentAnswersService
{
    private readonly IInstructorStudentAnswersRepository _answersRepository;

    public InstructorStudentAnswersService(IInstructorStudentAnswersRepository answersRepository)
    {
        _answersRepository = answersRepository;
    }

    /// <inheritdoc />
    public async Task<InstructorStudentAnswersResult> GetStudentExamAnswersAsync(
        int instructorId,
        int examId,
        int studentId,
        CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || examId <= 0 || studentId <= 0)
        {
            return InstructorStudentAnswersResult.InvalidRequest(
                "InstructorId, ExamId, and StudentId must be positive integers.");
        }

        var queryResult = await _answersRepository.GetStudentExamAnswersAsync(
            instructorId, examId, studentId, cancellationToken);

        return queryResult.Status switch
        {
            StudentAnswersQueryStatus.Forbidden => InstructorStudentAnswersResult.Forbidden(
                queryResult.ErrorMessage ?? "This exam's course is not assigned to the specified instructor."),
            StudentAnswersQueryStatus.NotFound => InstructorStudentAnswersResult.NotFound(
                queryResult.ErrorMessage ?? "Requested resource was not found."),
            StudentAnswersQueryStatus.Conflict => InstructorStudentAnswersResult.Conflict(
                queryResult.ErrorMessage ?? "Exam attempt is not submitted or not graded yet."),
            StudentAnswersQueryStatus.Success when queryResult.Data is not null =>
                InstructorStudentAnswersResult.Success(BuildReviewResponse(queryResult.Data)),
            _ => throw new InvalidOperationException($"Unexpected query status: {queryResult.Status}")
        };
    }

    /// <summary>
    /// Maps a validated exam attempt dataset into the answer review response DTO,
    /// normalizing answers, building choices, and computing overall counts.
    /// </summary>
    public static InstructorStudentAnswersResponseDto BuildReviewResponse(StudentExamAnswersDataset dataset)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        var attempt = dataset.Attempt;

        if (!attempt.SubmitTime.HasValue || !attempt.Score.HasValue)
        {
            throw new InvalidOperationException(
                $"Attempt for StudentID {attempt.StudentID} and ExamID {attempt.ExamID} is not submitted and graded.");
        }

        var seenQuestionIds = new HashSet<int>();
        var mappedQuestions = new List<InstructorQuestionReviewDto>(dataset.Questions.Count);

        int correctCount = 0;
        int incorrectCount = 0;
        int unansweredCount = 0;

        foreach (var q in dataset.Questions)
        {
            if (!seenQuestionIds.Add(q.QuestionID))
            {
                throw new InvalidOperationException(
                    $"Duplicate QuestionID {q.QuestionID} encountered in ExamID {attempt.ExamID}.");
            }

            var canonicalType = q.QuestionType.Trim();
            var normalizedModelAnswer = NormalizeAnswer(canonicalType, q.ModelAnswer)
                ?? throw new InvalidOperationException(
                    $"QuestionID {q.QuestionID} has an empty ModelAnswer.");

            var normalizedStudentAnswer = NormalizeAnswer(canonicalType, q.StudentAnswer);

            string status;
            bool isCorrect;

            if (normalizedStudentAnswer is null)
            {
                status = "Unanswered";
                isCorrect = false;
                unansweredCount++;
            }
            else
            {
                if (!q.Grade.HasValue)
                {
                    throw new InvalidOperationException(
                        $"Answered QuestionID {q.QuestionID} in graded ExamID {attempt.ExamID} for StudentID {attempt.StudentID} is missing a Grade.");
                }

                if (q.Grade.Value == 1)
                {
                    status = "Correct";
                    isCorrect = true;
                    correctCount++;
                }
                else if (q.Grade.Value == 0)
                {
                    status = "Incorrect";
                    isCorrect = false;
                    incorrectCount++;
                }
                else
                {
                    throw new InvalidOperationException(
                        $"Invalid Grade {q.Grade.Value} for QuestionID {q.QuestionID} in ExamID {attempt.ExamID}.");
                }
            }

            var choices = BuildChoices(canonicalType, q.Choices, normalizedModelAnswer, normalizedStudentAnswer);

            mappedQuestions.Add(new InstructorQuestionReviewDto
            {
                QuestionNumber = q.QuestionNumber,
                QuestionId = q.QuestionID,
                QuestionText = q.QuestionText,
                QuestionType = canonicalType,
                StudentAnswer = normalizedStudentAnswer,
                CorrectAnswer = normalizedModelAnswer,
                Grade = q.Grade,
                IsCorrect = isCorrect,
                Status = status,
                Choices = choices
            });
        }

        return new InstructorStudentAnswersResponseDto
        {
            StudentId = attempt.StudentID,
            StudentName = attempt.StudentName,
            ExamId = attempt.ExamID,
            ExamTitle = attempt.ExamTitle,
            CourseId = attempt.CourseID,
            Score = attempt.Score.Value,
            TotalQuestions = mappedQuestions.Count,
            CorrectAnswers = correctCount,
            IncorrectAnswers = incorrectCount,
            UnansweredQuestions = unansweredCount,
            Questions = mappedQuestions
        };
    }

    internal static string? NormalizeAnswer(string questionType, string? rawAnswer)
    {
        if (string.IsNullOrWhiteSpace(rawAnswer))
        {
            return null;
        }

        var trimmed = rawAnswer.Trim();

        if (string.Equals(questionType, "TF", StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(trimmed, "T", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(trimmed, "True", StringComparison.OrdinalIgnoreCase))
            {
                return "True";
            }

            if (string.Equals(trimmed, "F", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(trimmed, "False", StringComparison.OrdinalIgnoreCase))
            {
                return "False";
            }
        }

        return trimmed;
    }

    private static List<InstructorChoiceReviewDto> BuildChoices(
        string questionType,
        IReadOnlyList<InstructorExamChoiceReview> storedChoices,
        string normalizedModelAnswer,
        string? normalizedStudentAnswer)
    {
        if (string.Equals(questionType, "TF", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                CreateChoiceDto("True", "True", normalizedModelAnswer, normalizedStudentAnswer),
                CreateChoiceDto("False", "False", normalizedModelAnswer, normalizedStudentAnswer)
            ];
        }

        return storedChoices
            .Select(c => CreateChoiceDto(c.Value, c.Text, normalizedModelAnswer, normalizedStudentAnswer))
            .ToList();
    }

    private static InstructorChoiceReviewDto CreateChoiceDto(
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
