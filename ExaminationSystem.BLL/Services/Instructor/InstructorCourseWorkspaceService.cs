using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.BLL.Services.Instructor;

/// <summary>
/// Business service for the Instructor Course Workspace (Overview and Students &amp; Grades).
/// </summary>
public sealed class InstructorCourseWorkspaceService : IInstructorCourseWorkspaceService
{
    private const int PassMarkThreshold = 60;
    private readonly IInstructorCourseWorkspaceRepository _workspaceRepository;

    public InstructorCourseWorkspaceService(IInstructorCourseWorkspaceRepository workspaceRepository)
    {
        _workspaceRepository = workspaceRepository;
    }

    /// <inheritdoc />
    public async Task<InstructorWorkspaceResult<InstructorCourseOverviewResponseDto>> GetCourseOverviewAsync(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || courseId <= 0)
        {
            return InstructorWorkspaceResult<InstructorCourseOverviewResponseDto>.InvalidRequest(
                "InstructorId and CourseId must be positive integers.");
        }

        var queryResult = await _workspaceRepository.GetCourseOverviewAsync(instructorId, courseId, cancellationToken);
        if (queryResult.Status != WorkspaceQueryStatus.Success || queryResult.Data is null)
        {
            return MapFailure<InstructorCourseOverviewResponseDto>(queryResult.Status, queryResult.ErrorMessage);
        }

        var overview = queryResult.Data;
        return InstructorWorkspaceResult<InstructorCourseOverviewResponseDto>.Success(new InstructorCourseOverviewResponseDto
        {
            CourseId = overview.CourseID,
            CourseName = overview.CourseName,
            Description = overview.Description,
            NumberOfStudents = overview.NumberOfStudents,
            NumberOfExams = overview.NumberOfExams,
            NumberOfQuestions = overview.NumberOfQuestions
        });
    }

    /// <inheritdoc />
    public async Task<InstructorWorkspaceResult<InstructorCourseStudentsResponseDto>> GetCourseStudentsAsync(
        int instructorId,
        int courseId,
        int? examId = null,
        CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || courseId <= 0 || (examId.HasValue && examId.Value <= 0))
        {
            return InstructorWorkspaceResult<InstructorCourseStudentsResponseDto>.InvalidRequest(
                "InstructorId, CourseId, and ExamId (when provided) must be positive integers.");
        }

        var queryResult = await _workspaceRepository.GetCourseStudentsGradesAsync(
            instructorId, courseId, examId, cancellationToken);

        if (queryResult.Status != WorkspaceQueryStatus.Success || queryResult.Data is null)
        {
            return MapFailure<InstructorCourseStudentsResponseDto>(queryResult.Status, queryResult.ErrorMessage);
        }

        var rows = queryResult.Data;
        var (statistics, distribution) = CalculateStatisticsAndDistribution(rows);

        var students = rows.Select(row => new InstructorCourseStudentDto
        {
            StudentId = row.StudentID,
            StudentName = row.StudentName,
            Email = row.Email,
            ExamId = row.ExamID,
            ExamTitle = row.ExamTitle,
            Status = row.Status,
            StartTime = row.StartTime,
            SubmitTime = row.SubmitTime,
            Score = row.Score,
            Result = row.Result
        }).ToList();

        return InstructorWorkspaceResult<InstructorCourseStudentsResponseDto>.Success(new InstructorCourseStudentsResponseDto
        {
            InstructorId = instructorId,
            CourseId = courseId,
            ExamId = examId,
            Statistics = statistics,
            ScoreDistribution = distribution,
            Students = students
        });
    }

    /// <summary>
    /// Computes performance statistics and fixed-bucket score distribution from student grade rows.
    /// </summary>
    public static (InstructorCourseStatisticsDto Statistics, IReadOnlyList<ScoreDistributionDto> Distribution)
        CalculateStatisticsAndDistribution(IReadOnlyList<InstructorCourseStudentGrade> rows)
    {
        var enrolledStudents = rows.Count;
        var tookExam = rows.Count(r => r.ExamID.HasValue);

        var gradedScores = rows
            .Where(r => string.Equals(r.Status, "Completed", StringComparison.OrdinalIgnoreCase) && r.Score.HasValue)
            .Select(r => r.Score!.Value)
            .ToList();

        var gradedStudents = gradedScores.Count;

        int passed = 0;
        int failed = 0;
        decimal? passRate = null;
        decimal? averageScore = null;
        decimal? highestScore = null;
        decimal? lowestScore = null;

        int bucket0To59 = 0;
        int bucket60To69 = 0;
        int bucket70To79 = 0;
        int bucket80To89 = 0;
        int bucket90To100 = 0;

        if (gradedStudents > 0)
        {
            decimal sum = 0m;
            decimal min = gradedScores[0];
            decimal max = gradedScores[0];

            foreach (var score in gradedScores)
            {
                sum += score;
                if (score < min) min = score;
                if (score > max) max = score;

                if (score >= PassMarkThreshold)
                {
                    passed++;
                }
                else
                {
                    failed++;
                }

                if (score >= 0m && score < 60m)
                    bucket0To59++;
                else if (score >= 60m && score < 70m)
                    bucket60To69++;
                else if (score >= 70m && score < 80m)
                    bucket70To79++;
                else if (score >= 80m && score < 90m)
                    bucket80To89++;
                else if (score >= 90m && score <= 100m)
                    bucket90To100++;
            }

            passRate = Math.Round((decimal)passed / gradedStudents * 100m, 2, MidpointRounding.AwayFromZero);
            averageScore = Math.Round(sum / gradedStudents, 2, MidpointRounding.AwayFromZero);
            highestScore = max;
            lowestScore = min;
        }

        var statistics = new InstructorCourseStatisticsDto
        {
            EnrolledStudents = enrolledStudents,
            TookExam = tookExam,
            GradedStudents = gradedStudents,
            Passed = passed,
            Failed = failed,
            PassMark = PassMarkThreshold,
            PassRate = passRate,
            AverageScore = averageScore,
            HighestScore = highestScore,
            LowestScore = lowestScore
        };

        var distribution = new List<ScoreDistributionDto>(5)
        {
            new() { Range = "0-59", Count = bucket0To59 },
            new() { Range = "60-69", Count = bucket60To69 },
            new() { Range = "70-79", Count = bucket70To79 },
            new() { Range = "80-89", Count = bucket80To89 },
            new() { Range = "90-100", Count = bucket90To100 }
        };

        return (statistics, distribution);
    }

    private static InstructorWorkspaceResult<T> MapFailure<T>(WorkspaceQueryStatus status, string? errorMessage)
    {
        var message = errorMessage ?? "Unable to process course workspace request.";
        return status switch
        {
            WorkspaceQueryStatus.InvalidInput => InstructorWorkspaceResult<T>.InvalidRequest(message),
            WorkspaceQueryStatus.Forbidden => InstructorWorkspaceResult<T>.Forbidden(message),
            WorkspaceQueryStatus.InstructorNotFound or
            WorkspaceQueryStatus.CourseNotFound or
            WorkspaceQueryStatus.ExamNotFound => InstructorWorkspaceResult<T>.NotFound(message),
            _ => throw new InvalidOperationException($"Unexpected workspace query status: {status}")
        };
    }
}
