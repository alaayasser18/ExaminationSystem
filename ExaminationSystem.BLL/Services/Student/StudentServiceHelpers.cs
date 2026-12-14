using ExaminationSystem.BLL.DTOs.Student.Responses;
using ExaminationSystem.BLL.Interfaces.Student;
using ExaminationSystem.DAL.Interfaces.Student;
using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.BLL.Services.Student;

/// <summary>
/// Shared mapping and answer normalization helpers for Student services.
/// </summary>
internal static class StudentServiceHelpers
{
    internal const int PassMark = 60;

    internal static StudentServiceResult<T> MapFailure<T>(StudentQueryStatus status, string? errorMessage)
    {
        var message = errorMessage ?? "Unable to process student request.";
        return status switch
        {
            StudentQueryStatus.InvalidInput => StudentServiceResult<T>.InvalidRequest(message),
            StudentQueryStatus.Forbidden => StudentServiceResult<T>.Forbidden(message),
            StudentQueryStatus.NotFound => StudentServiceResult<T>.NotFound(message),
            StudentQueryStatus.Conflict => StudentServiceResult<T>.Conflict(message),
            _ => throw new InvalidOperationException($"Unexpected student query status: {status}")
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

    internal static string? NormalizeSavedAnswerText(string? rawAnswer)
    {
        if (string.IsNullOrWhiteSpace(rawAnswer))
        {
            return null;
        }

        var trimmed = rawAnswer.Trim();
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

        return trimmed;
    }

    internal static List<StudentExamChoiceDto> BuildSessionChoices(
        string questionType,
        IReadOnlyList<StudentExamChoiceItem> storedChoices)
    {
        if (string.Equals(questionType, "TF", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                new StudentExamChoiceDto { Value = "True", Text = "True" },
                new StudentExamChoiceDto { Value = "False", Text = "False" }
            ];
        }

        return storedChoices.Select(c => new StudentExamChoiceDto
        {
            Value = c.Value,
            Text = c.Text
        }).ToList();
    }

    internal static StudentExamSessionResponseDto BuildSessionResponse(StudentExamSessionDataset dataset)
    {
        var attempt = dataset.Attempt;
        var expiresAt = attempt.StartTime.AddMinutes(attempt.Duration);
        var remaining = (int)Math.Ceiling((expiresAt - DateTime.Now).TotalSeconds);
        if (remaining < 0)
        {
            remaining = 0;
        }

        var questions = dataset.Questions.Select(q =>
        {
            var canonicalType = q.QuestionType.Trim();
            return new StudentExamQuestionDto
            {
                QuestionNumber = q.QuestionNumber,
                QuestionId = q.QuestionID,
                QuestionText = q.QuestionText,
                QuestionType = canonicalType,
                SavedAnswer = NormalizeAnswer(canonicalType, q.StudentAnswer),
                Choices = BuildSessionChoices(canonicalType, q.Choices)
            };
        }).ToList();

        return new StudentExamSessionResponseDto
        {
            StudentId = attempt.StudentID,
            StudentName = attempt.StudentName,
            ExamId = attempt.ExamID,
            Title = attempt.ExamTitle,
            CourseId = attempt.CourseID,
            CourseName = attempt.CourseName,
            Duration = attempt.Duration,
            StartTime = attempt.StartTime,
            ExpiresAt = expiresAt,
            RemainingSeconds = remaining,
            IsResumed = dataset.IsResumed,
            TotalQuestions = questions.Count,
            Questions = questions
        };
    }

    internal static string GetPassFailResult(decimal score) =>
        score >= PassMark ? "Pass" : "Fail";
}
