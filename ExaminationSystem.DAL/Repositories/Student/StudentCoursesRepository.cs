using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Shared;
using ExaminationSystem.DAL.Interfaces.Student;
using ExaminationSystem.Models.Entities;
using ExaminationSystem.Models.ReadModels;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Student;

/// <summary>
/// ADO.NET repository for student enrolled courses, topics, and available course exams.
/// </summary>
public sealed class StudentCoursesRepository : IStudentCoursesRepository
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ICourseRepository _courseRepository;

    public StudentCoursesRepository(
        IDbConnectionFactory connectionFactory,
        ICourseRepository courseRepository)
    {
        _connectionFactory = connectionFactory;
        _courseRepository = courseRepository;
    }

    /// <inheritdoc />
    public async Task<StudentQueryResult<IReadOnlyList<StudentCourseSummary>>> GetStudentCoursesAsync(
        int studentId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (await StudentRepositoryHelpers.GetStudentByIdAsync(connection, studentId, cancellationToken) is null)
        {
            return StudentQueryResult<IReadOnlyList<StudentCourseSummary>>.Failure(
                StudentQueryStatus.NotFound, "The specified student does not exist.");
        }

        var enrolledCourseIds = await GetEnrolledCourseIdsAsync(connection, studentId, cancellationToken);
        if (enrolledCourseIds.Count == 0)
        {
            return StudentQueryResult<IReadOnlyList<StudentCourseSummary>>.Success([]);
        }

        var allCourses = (await _courseRepository.GetAllAsync(cancellationToken))
            .ToDictionary(c => c.CourseID);
        var allExams = await StudentRepositoryHelpers.GetExamsAsync(connection, null, null, cancellationToken);
        var studentAttempts = (await StudentRepositoryHelpers.GetStudentExamRowsAsync(connection, studentId, null, cancellationToken))
            .ToDictionary(a => a.ExamID);

        var examsByCourse = allExams.GroupBy(e => e.CourseID)
            .ToDictionary(g => g.Key, g => g.ToList());

        var summaries = new List<StudentCourseSummary>(enrolledCourseIds.Count);
        foreach (var courseId in enrolledCourseIds.Distinct().OrderBy(id => id))
        {
            if (!allCourses.TryGetValue(courseId, out var course))
            {
                continue;
            }

            var courseExams = examsByCourse.GetValueOrDefault(courseId, []);
            int completedCount = 0;
            int inProgressCount = 0;

            foreach (var exam in courseExams)
            {
                if (studentAttempts.TryGetValue(exam.ExamID, out var attempt))
                {
                    if (attempt.SubmitTime.HasValue && attempt.Score.HasValue)
                    {
                        completedCount++;
                    }
                    else if (!attempt.SubmitTime.HasValue)
                    {
                        inProgressCount++;
                    }
                }
            }

            summaries.Add(new StudentCourseSummary
            {
                CourseID = course.CourseID,
                CourseName = course.CourseName,
                Description = course.Description,
                TotalExamsCount = courseExams.Count,
                CompletedExamsCount = completedCount,
                InProgressExamsCount = inProgressCount
            });
        }

        return StudentQueryResult<IReadOnlyList<StudentCourseSummary>>.Success(
            summaries.OrderBy(c => c.CourseName).ToList());
    }

    /// <inheritdoc />
    public async Task<StudentQueryResult<StudentCourseTopicsDataset>> GetCourseTopicsAsync(
        int studentId, int courseId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (await StudentRepositoryHelpers.GetStudentByIdAsync(connection, studentId, cancellationToken) is null)
        {
            return StudentQueryResult<StudentCourseTopicsDataset>.Failure(
                StudentQueryStatus.NotFound, "The specified student does not exist.");
        }

        var course = await StudentRepositoryHelpers.GetCourseByIdAsync(connection, courseId, cancellationToken);
        if (course is null)
        {
            return StudentQueryResult<StudentCourseTopicsDataset>.Failure(
                StudentQueryStatus.NotFound, "The specified course does not exist.");
        }

        if (!await StudentRepositoryHelpers.IsStudentEnrolledAsync(connection, studentId, courseId, cancellationToken))
        {
            return StudentQueryResult<StudentCourseTopicsDataset>.Failure(
                StudentQueryStatus.Forbidden, "Student is not enrolled in the specified course.");
        }

        var topicIds = await GetCourseTopicIdsAsync(connection, courseId, cancellationToken);
        if (topicIds.Count == 0)
        {
            return StudentQueryResult<StudentCourseTopicsDataset>.Success(new StudentCourseTopicsDataset
            {
                CourseID = course.CourseID,
                CourseName = course.CourseName,
                Topics = []
            });
        }

        var allTopics = await GetAllTopicsLookupAsync(connection, cancellationToken);
        var topics = new List<Topic>(topicIds.Count);
        foreach (var topicId in topicIds.Distinct().OrderBy(id => id))
        {
            if (allTopics.TryGetValue(topicId, out var topic))
            {
                topics.Add(topic);
            }
        }

        return StudentQueryResult<StudentCourseTopicsDataset>.Success(new StudentCourseTopicsDataset
        {
            CourseID = course.CourseID,
            CourseName = course.CourseName,
            Topics = topics
        });
    }

    /// <inheritdoc />
    public async Task<StudentQueryResult<StudentCourseExamsDataset>> GetCourseExamsAsync(
        int studentId, int courseId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (await StudentRepositoryHelpers.GetStudentByIdAsync(connection, studentId, cancellationToken) is null)
        {
            return StudentQueryResult<StudentCourseExamsDataset>.Failure(
                StudentQueryStatus.NotFound, "The specified student does not exist.");
        }

        var course = await StudentRepositoryHelpers.GetCourseByIdAsync(connection, courseId, cancellationToken);
        if (course is null)
        {
            return StudentQueryResult<StudentCourseExamsDataset>.Failure(
                StudentQueryStatus.NotFound, "The specified course does not exist.");
        }

        if (!await StudentRepositoryHelpers.IsStudentEnrolledAsync(connection, studentId, courseId, cancellationToken))
        {
            return StudentQueryResult<StudentCourseExamsDataset>.Failure(
                StudentQueryStatus.Forbidden, "Student is not enrolled in the specified course.");
        }

        var exams = await StudentRepositoryHelpers.GetExamsAsync(connection, null, courseId, cancellationToken);
        if (exams.Count == 0)
        {
            return StudentQueryResult<StudentCourseExamsDataset>.Success(new StudentCourseExamsDataset
            {
                CourseID = course.CourseID,
                CourseName = course.CourseName,
                Exams = []
            });
        }

        var questionCounts = await StudentRepositoryHelpers.GetQuestionCountsByExamAsync(connection, cancellationToken);
        var attempts = (await StudentRepositoryHelpers.GetStudentExamRowsAsync(connection, studentId, null, cancellationToken))
            .ToDictionary(a => a.ExamID);

        var items = exams.Select(e =>
        {
            attempts.TryGetValue(e.ExamID, out var attempt);
            return new StudentCourseExamItem
            {
                ExamID = e.ExamID,
                Title = e.Title,
                ExamDate = e.ExamDate,
                Duration = e.Duration,
                QuestionsCount = questionCounts.GetValueOrDefault(e.ExamID, 0),
                StartTime = attempt?.StartTime,
                SubmitTime = attempt?.SubmitTime,
                Score = attempt?.Score
            };
        }).ToList();

        return StudentQueryResult<StudentCourseExamsDataset>.Success(new StudentCourseExamsDataset
        {
            CourseID = course.CourseID,
            CourseName = course.CourseName,
            Exams = items
        });
    }

    private static async Task<List<int>> GetEnrolledCourseIdsAsync(
        SqlConnection connection, int studentId, CancellationToken cancellationToken)
    {
        var ids = new List<int>();
        await using var cmd = StudentRepositoryHelpers.CreateStoredProcCommand(connection, "dbo.sp_Student_Course_Select");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = studentId });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var courseIdOrd = reader.GetOrdinal("CourseID");
        while (await reader.ReadAsync(cancellationToken))
        {
            ids.Add(reader.GetInt32(courseIdOrd));
        }

        return ids;
    }

    private static async Task<List<int>> GetCourseTopicIdsAsync(
        SqlConnection connection, int courseId, CancellationToken cancellationToken)
    {
        var ids = new List<int>();
        await using var cmd = StudentRepositoryHelpers.CreateStoredProcCommand(connection, "dbo.sp_Course_Topic_Select");
        cmd.Parameters.Add(new SqlParameter("@TopicID", SqlDbType.Int) { Value = DBNull.Value });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var topicIdOrd = reader.GetOrdinal("TopicID");
        while (await reader.ReadAsync(cancellationToken))
        {
            ids.Add(reader.GetInt32(topicIdOrd));
        }

        return ids;
    }

    private static async Task<Dictionary<int, Topic>> GetAllTopicsLookupAsync(
        SqlConnection connection, CancellationToken cancellationToken)
    {
        var map = new Dictionary<int, Topic>();
        await using var cmd = StudentRepositoryHelpers.CreateStoredProcCommand(connection, "dbo.sp_Topic_Select");
        cmd.Parameters.Add(new SqlParameter("@TopicID", SqlDbType.Int) { Value = DBNull.Value });
        cmd.Parameters.Add(new SqlParameter("@TopicName", SqlDbType.NVarChar, 150) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var idOrd = reader.GetOrdinal("TopicID");
        var nameOrd = reader.GetOrdinal("TopicName");
        while (await reader.ReadAsync(cancellationToken))
        {
            var id = reader.GetInt32(idOrd);
            map[id] = new Topic
            {
                TopicID = id,
                TopicName = reader.GetString(nameOrd)
            };
        }

        return map;
    }
}
