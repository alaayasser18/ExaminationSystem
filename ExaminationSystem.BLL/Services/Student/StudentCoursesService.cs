using ExaminationSystem.BLL.DTOs.Student.Responses;
using ExaminationSystem.BLL.Interfaces.Student;
using ExaminationSystem.DAL.Interfaces.Student;

namespace ExaminationSystem.BLL.Services.Student;

/// <summary>
/// Business service for student enrolled courses, topics, and available course exams.
/// </summary>
public sealed class StudentCoursesService : IStudentCoursesService
{
    private readonly IStudentCoursesRepository _coursesRepository;

    public StudentCoursesService(IStudentCoursesRepository coursesRepository)
    {
        _coursesRepository = coursesRepository;
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<IReadOnlyList<StudentCourseResponseDto>>> GetCoursesAsync(
        int studentId,
        CancellationToken cancellationToken = default)
    {
        if (studentId <= 0)
        {
            return StudentServiceResult<IReadOnlyList<StudentCourseResponseDto>>.InvalidRequest(
                "StudentId must be a positive integer.");
        }

        var queryResult = await _coursesRepository.GetStudentCoursesAsync(studentId, cancellationToken);
        if (queryResult.Status != StudentQueryStatus.Success || queryResult.Data is null)
        {
            return StudentServiceHelpers.MapFailure<IReadOnlyList<StudentCourseResponseDto>>(
                queryResult.Status, queryResult.ErrorMessage);
        }

        var dtos = queryResult.Data.Select(c => new StudentCourseResponseDto
        {
            CourseId = c.CourseID,
            CourseName = c.CourseName,
            Description = c.Description,
            TotalExamsCount = c.TotalExamsCount,
            CompletedExamsCount = c.CompletedExamsCount,
            InProgressExamsCount = c.InProgressExamsCount
        }).ToList();

        return StudentServiceResult<IReadOnlyList<StudentCourseResponseDto>>.Success(dtos);
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<StudentCourseTopicsResponseDto>> GetCourseTopicsAsync(
        int studentId,
        int courseId,
        CancellationToken cancellationToken = default)
    {
        if (studentId <= 0 || courseId <= 0)
        {
            return StudentServiceResult<StudentCourseTopicsResponseDto>.InvalidRequest(
                "StudentId and CourseId must be positive integers.");
        }

        var queryResult = await _coursesRepository.GetCourseTopicsAsync(studentId, courseId, cancellationToken);
        if (queryResult.Status != StudentQueryStatus.Success || queryResult.Data is null)
        {
            return StudentServiceHelpers.MapFailure<StudentCourseTopicsResponseDto>(
                queryResult.Status, queryResult.ErrorMessage);
        }

        var topics = queryResult.Data.Topics.Select(t => new StudentCourseTopicItemDto
        {
            TopicId = t.TopicID,
            TopicName = t.TopicName
        }).ToList();

        return StudentServiceResult<StudentCourseTopicsResponseDto>.Success(new StudentCourseTopicsResponseDto
        {
            CourseId = queryResult.Data.CourseID,
            CourseName = queryResult.Data.CourseName,
            TotalTopics = topics.Count,
            Topics = topics
        });
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<StudentCourseExamsResponseDto>> GetCourseExamsAsync(
        int studentId,
        int courseId,
        CancellationToken cancellationToken = default)
    {
        if (studentId <= 0 || courseId <= 0)
        {
            return StudentServiceResult<StudentCourseExamsResponseDto>.InvalidRequest(
                "StudentId and CourseId must be a positive integer.");
        }

        var queryResult = await _coursesRepository.GetCourseExamsAsync(studentId, courseId, cancellationToken);
        if (queryResult.Status != StudentQueryStatus.Success || queryResult.Data is null)
        {
            return StudentServiceHelpers.MapFailure<StudentCourseExamsResponseDto>(
                queryResult.Status, queryResult.ErrorMessage);
        }

        var now = DateTime.Now;
        var exams = queryResult.Data.Exams.Select(e =>
        {
            DateTime? expiresAt = e.StartTime?.AddMinutes(e.Duration);
            string status;
            string? result = null;
            bool canStart = false;
            bool canResume = false;
            bool canViewResult = false;

            if (!e.StartTime.HasValue)
            {
                status = "NotStarted";
                canStart = e.QuestionsCount > 0;
            }
            else if (!e.SubmitTime.HasValue)
            {
                if (expiresAt.HasValue && now > expiresAt.Value)
                {
                    status = "Expired";
                }
                else
                {
                    status = "InProgress";
                    canResume = e.QuestionsCount > 0;
                }
            }
            else if (!e.Score.HasValue)
            {
                status = "Submitted";
            }
            else
            {
                status = "Completed";
                result = StudentServiceHelpers.GetPassFailResult(e.Score.Value);
                canViewResult = true;
            }

            return new StudentCourseExamSummaryDto
            {
                ExamId = e.ExamID,
                Title = e.Title,
                ExamDate = e.ExamDate,
                Duration = e.Duration,
                QuestionsCount = e.QuestionsCount,
                Status = status,
                StartTime = e.StartTime,
                ExpiresAt = expiresAt,
                SubmitTime = e.SubmitTime,
                Score = e.Score,
                Result = result,
                CanStart = canStart,
                CanResume = canResume,
                CanViewResult = canViewResult
            };
        }).ToList();

        return StudentServiceResult<StudentCourseExamsResponseDto>.Success(new StudentCourseExamsResponseDto
        {
            CourseId = queryResult.Data.CourseID,
            CourseName = queryResult.Data.CourseName,
            Exams = exams
        });
    }
}
