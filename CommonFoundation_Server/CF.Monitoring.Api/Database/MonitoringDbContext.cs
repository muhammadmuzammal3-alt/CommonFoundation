using Microsoft.EntityFrameworkCore;

namespace CF.Monitoring.Api.Database
{

    /// <summary>
    /// Database context for Monitoring and related entities (if any)
    /// </summary>
    public class MonitoringDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MonitoringDbContext"/> class.
        /// </summary>
        /// <param name="options">DB Context options/configs</param>
        public MonitoringDbContext(DbContextOptions<MonitoringDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Lifecycle method triggers when the model is being created
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }
    }
}
