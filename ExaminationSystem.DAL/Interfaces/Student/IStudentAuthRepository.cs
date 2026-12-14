namespace ExaminationSystem.DAL.Interfaces.Student;

/// <summary>
/// Data access contract for student lookup via <c>dbo.sp_select_student</c>.
/// </summary>
public interface IStudentAuthRepository
{
    /// <summary>
    /// Retrieves a student by ID.
    /// </summary>
    Task<Models.Entities.Student?> GetByIdAsync(int studentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves students matching the specified name (case-insensitive trimmed match).
    /// </summary>
    Task<IReadOnlyList<Models.Entities.Student>> GetByNameAsync(string studentName, CancellationToken cancellationToken = default);
}
