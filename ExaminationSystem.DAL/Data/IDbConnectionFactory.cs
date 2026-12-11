using System.Data;

namespace ExaminationSystem.DAL.Data;

/// <summary>
/// Defines a factory for creating and opening SQL Server database connections.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Creates and asynchronously opens a new database connection.
    /// Callers are responsible for disposing the returned connection.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An open <see cref="IDbConnection"/> instance.</returns>
    Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
}
