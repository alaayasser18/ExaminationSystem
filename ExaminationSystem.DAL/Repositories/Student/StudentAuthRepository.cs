using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Student;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Student;

/// <summary>
/// ADO.NET repository for student lookup via <c>dbo.sp_select_student</c>.
/// </summary>
public sealed class StudentAuthRepository : IStudentAuthRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public StudentAuthRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<Models.Entities.Student?> GetByIdAsync(
        int studentId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        return await StudentRepositoryHelpers.GetStudentByIdAsync(connection, studentId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Models.Entities.Student>> GetByNameAsync(
        string studentName, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        var allStudents = await StudentRepositoryHelpers.GetAllStudentsAsync(connection, cancellationToken);

        return allStudents
            .Where(s => string.Equals(s.StudentName.Trim(), studentName, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
