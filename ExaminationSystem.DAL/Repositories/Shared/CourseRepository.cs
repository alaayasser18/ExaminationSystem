using System.Data;
using System.Data.Common;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Shared;
using ExaminationSystem.Models.Entities;

namespace ExaminationSystem.DAL.Repositories.Shared;

/// <summary>
/// ADO.NET repository for accessing course data via SQL Server Stored Procedures.
/// </summary>
public sealed class CourseRepository : ICourseRepository
{
    private const string SelectProcedureName = "dbo.sp_Course_Select";
    private readonly IDbConnectionFactory _connectionFactory;

    public CourseRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var courses = new List<Course>();

        await using var connection = (DbConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = SelectProcedureName;
        command.CommandType = CommandType.StoredProcedure;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var courseIdOrdinal = reader.GetOrdinal("CourseID");
        var courseNameOrdinal = reader.GetOrdinal("CourseName");
        var descriptionOrdinal = reader.GetOrdinal("Description");

        while (await reader.ReadAsync(cancellationToken))
        {
            courses.Add(new Course
            {
                CourseID = reader.GetInt32(courseIdOrdinal),
                CourseName = reader.GetString(courseNameOrdinal),
                Description = reader.IsDBNull(descriptionOrdinal)
                    ? null
                    : reader.GetString(descriptionOrdinal)
            });
        }

        return courses;
    }
}
