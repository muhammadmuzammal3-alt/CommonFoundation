using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace CF.HealthChecks
{
    /// <summary>
    /// The sql connection health check.
    /// </summary>
    public class SqlConnectionHealthCheck : IHealthCheck
    {
        private static readonly string DefaultTestQuery = "Select 1";

        /// <summary>
        /// Gets the connection string.
        /// </summary>
        public string ConnectionString { get; }

        /// <summary>
        /// Gets the test query.
        /// </summary>
        public string TestQuery { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlConnectionHealthCheck"/> class.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public SqlConnectionHealthCheck(string connectionString)
            : this(connectionString, testQuery: DefaultTestQuery) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlConnectionHealthCheck"/> class.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="testQuery">The test query.</param>
        public SqlConnectionHealthCheck(string connectionString, string testQuery)
        {
            ConnectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            TestQuery = testQuery;
        }

        /// <summary>
        /// Checks the health async.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A Task.</returns>
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default(CancellationToken))
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    await connection.OpenAsync(cancellationToken);

                    if (TestQuery != null)
                    {
                        var command = connection.CreateCommand();
                        command.CommandText = TestQuery;
                        command.CommandTimeout = 2;  // <-- set a very low timeout (configurable) for this super light select. In case of timeout expiration set status to Degraded!!!
                        await command.ExecuteNonQueryAsync(cancellationToken);
                    }
                }
                catch (SqlException dbex)
                {
                    if (dbex.Number == -2)
                    {
                        //handle timeout, set status to Degraded
                        return new HealthCheckResult(status: HealthStatus.Degraded, exception: dbex);
                    }
                    return new HealthCheckResult(status: HealthStatus.Unhealthy, exception: dbex);
                }
            }

            return HealthCheckResult.Healthy();
        }
    }
}
