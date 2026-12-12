using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.Models.Entities;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Instructor;

/// <summary>
/// ADO.NET repository for retrieving course topics using <c>dbo.sp_Course_Topic_Select</c>
/// and <c>dbo.sp_Topic_Select</c>.
/// </summary>
public sealed class InstructorCourseTopicsRepository : IInstructorCourseTopicsRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public InstructorCourseTopicsRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<CourseTopicsQueryResult> GetCourseTopicsAsync(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (!await InstructorExistsAsync(connection, instructorId, cancellationToken))
        {
            return CourseTopicsQueryResult.NotFound("The specified instructor does not exist.");
        }

        if (!await CourseExistsAsync(connection, courseId, cancellationToken))
        {
            return CourseTopicsQueryResult.NotFound("The specified course does not exist.");
        }

        if (!await IsCourseAssignedAsync(connection, instructorId, courseId, cancellationToken))
        {
            return CourseTopicsQueryResult.Forbidden("This course is not assigned to the specified instructor.");
        }

        var courseTopicIds = await GetCourseTopicIdsAsync(connection, courseId, cancellationToken);
        if (courseTopicIds.Count == 0)
        {
            return CourseTopicsQueryResult.Success(new CourseTopicsDataset
            {
                CourseID = courseId,
                Topics = []
            });
        }

        var allTopics = await GetAllTopicsLookupAsync(connection, cancellationToken);
        var topics = new List<Topic>(courseTopicIds.Count);

        foreach (var topicId in courseTopicIds.Distinct().OrderBy(id => id))
        {
            if (!allTopics.TryGetValue(topicId, out var topic))
            {
                throw new InvalidOperationException(
                    $"TopicID {topicId} referenced by CourseID {courseId} was not found.");
            }

            topics.Add(topic);
        }

        return CourseTopicsQueryResult.Success(new CourseTopicsDataset
        {
            CourseID = courseId,
            Topics = topics
        });
    }

    private static async Task<bool> InstructorExistsAsync(
        SqlConnection connection, int instructorId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_select_instructor");
        cmd.Parameters.Add(new SqlParameter("@instructorid", SqlDbType.Int) { Value = instructorId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    private static async Task<bool> CourseExistsAsync(
        SqlConnection connection, int courseId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Course_Select");
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        cmd.Parameters.Add(new SqlParameter("@CourseName", SqlDbType.NVarChar, 100) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    private static async Task<bool> IsCourseAssignedAsync(
        SqlConnection connection, int instructorId, int courseId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Teaches_Select");
        cmd.Parameters.Add(new SqlParameter("@InstructorID", SqlDbType.Int) { Value = instructorId });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    private static async Task<List<int>> GetCourseTopicIdsAsync(
        SqlConnection connection, int courseId, CancellationToken cancellationToken)
    {
        var ids = new List<int>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Course_Topic_Select");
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
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Topic_Select");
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

    private static SqlCommand CreateStoredProcCommand(SqlConnection connection, string procedureName) =>
        new(procedureName, connection) { CommandType = CommandType.StoredProcedure };
}
