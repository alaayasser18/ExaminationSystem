using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ExaminationSystem.DAL.Data;

/// <summary>
/// Creates and opens <see cref="SqlConnection"/> instances on demand using the configured connection string.
/// </summary>
public sealed class DbConnectionFactory : IDbConnectionFactory
{
    private const string ConnectionStringName = "DefaultConnection";
    private readonly string _connectionString;

    /// <summary>
    /// Initializes a new instance of the <see cref="DbConnectionFactory"/> class.
    /// </summary>
    /// <param name="configuration">The application configuration containing connection strings.</param>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the <c>DefaultConnection</c> connection string is missing or empty.
    /// </exception>
    public DbConnectionFactory(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is not configured. " +
                "Set it via User Secrets, environment variables, or appsettings.Development.json.");
        }

        _connectionString = connectionString;
    }

    /// <inheritdoc />
    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        // Always create a new connection per operation so ADO.NET connection pooling
        // manages underlying physical connections safely without sharing one open SqlConnection.
        var connection = new SqlConnection(_connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
