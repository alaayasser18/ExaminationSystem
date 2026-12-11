using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Instructor;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Instructor;

/// <summary>
/// ADO.NET repository for instructor login lookup via <c>dbo.sp_Instructor_Login</c>.
/// </summary>
public sealed class InstructorAuthRepository : IInstructorAuthRepository
{
    private const string LoginProcedureName = "dbo.sp_Instructor_Login";
    private readonly IDbConnectionFactory _connectionFactory;

    public InstructorAuthRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Models.Entities.Instructor>> GetByNameAsync(
        string instructorName,
        CancellationToken cancellationToken = default)
    {
        var instructors = new List<Models.Entities.Instructor>();

        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(LoginProcedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@InstructorName", SqlDbType.NVarChar, 100)
        {
            Value = instructorName
        });

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var instructorIdOrdinal = reader.GetOrdinal("InstructorID");
        var instructorNameOrdinal = reader.GetOrdinal("InstructorName");
        var departmentIdOrdinal = reader.GetOrdinal("DepartmentID");

        while (await reader.ReadAsync(cancellationToken))
        {
            instructors.Add(new Models.Entities.Instructor
            {
                InstructorID = reader.GetInt32(instructorIdOrdinal),
                InstructorName = reader.GetString(instructorNameOrdinal),
                DepartmentID = reader.GetInt32(departmentIdOrdinal)
            });
        }

        return instructors;
    }
}
