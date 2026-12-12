using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Shared;
using ExaminationSystem.Models.Entities;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Shared;

/// <summary>
/// ADO.NET repository for accessing department data via <c>dbo.sp_Select_Department</c>.
/// </summary>
public sealed class DepartmentRepository : IDepartmentRepository
{
    private const string SelectProcedureName = "dbo.sp_Select_Department";
    private readonly IDbConnectionFactory _connectionFactory;

    public DepartmentRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<Department?> GetByIdAsync(int departmentId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(SelectProcedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@departmentid", SqlDbType.Int)
        {
            Value = departmentId
        });

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new Department
        {
            DepartmentID = reader.GetInt32(reader.GetOrdinal("DepartmentID")),
            DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName")),
            BranchID = reader.GetInt32(reader.GetOrdinal("BranchID"))
        };
    }
}
