using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Shared;
using ExaminationSystem.Models.Entities;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Shared;

/// <summary>
/// ADO.NET repository for accessing branch data via <c>dbo.sp_Select_Branch</c>.
/// </summary>
public sealed class BranchRepository : IBranchRepository
{
    private const string SelectProcedureName = "dbo.sp_Select_Branch";
    private readonly IDbConnectionFactory _connectionFactory;

    public BranchRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<Branch?> GetByIdAsync(int branchId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(SelectProcedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@branchid", SqlDbType.Int)
        {
            Value = branchId
        });

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        var branchLocationOrdinal = reader.GetOrdinal("BranchLocation");

        return new Branch
        {
            BranchID = reader.GetInt32(reader.GetOrdinal("BranchID")),
            BranchName = reader.GetString(reader.GetOrdinal("BranchName")),
            BranchLocation = reader.IsDBNull(branchLocationOrdinal)
                ? null
                : reader.GetString(branchLocationOrdinal)
        };
    }
}
