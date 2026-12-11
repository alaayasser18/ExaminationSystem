using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.Models.ReadModels;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Instructor;

/// <summary>
/// ADO.NET repository for retrieving instructor course assignments via <c>dbo.sp_Report_Instructor_Courses</c>.
/// </summary>
public sealed class InstructorCourseRepository : IInstructorCourseRepository
{
    private const string ReportProcedureName = "dbo.sp_Report_Instructor_Courses";
    private const int InstructorNotFoundSqlErrorNumber = 50042;
    private readonly IDbConnectionFactory _connectionFactory;

    public InstructorCourseRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<InstructorCourseSummary>?> GetByInstructorIdAsync(
        int instructorId,
        CancellationToken cancellationToken = default)
    {
        var courses = new List<InstructorCourseSummary>();

        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(ReportProcedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@InstructorID", SqlDbType.Int)
        {
            Value = instructorId
        });

        try
        {
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var courseIdOrdinal = reader.GetOrdinal("CourseID");
            var courseNameOrdinal = reader.GetOrdinal("CourseName");
            var numberOfStudentsOrdinal = reader.GetOrdinal("NumberOfStudents");

            while (await reader.ReadAsync(cancellationToken))
            {
                courses.Add(new InstructorCourseSummary
                {
                    CourseID = reader.GetInt32(courseIdOrdinal),
                    CourseName = reader.GetString(courseNameOrdinal),
                    NumberOfStudents = reader.GetInt32(numberOfStudentsOrdinal)
                });
            }

            return courses;
        }
        catch (SqlException ex) when (ex.Number == InstructorNotFoundSqlErrorNumber)
        {
            // Translate expected SQL error 50042 into a provider-independent not-found outcome.
            return null;
        }
    }
}
