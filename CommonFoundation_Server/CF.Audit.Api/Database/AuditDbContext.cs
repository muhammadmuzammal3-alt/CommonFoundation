using CF.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CF.Audit.Api.Database
{
    /// <summary>
    /// Database context for Audits and related entities (if any)
    /// </summary>
    public class AuditDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AuditDbContext"/> class.
        /// </summary>
        /// <param name="options">DB Context options/configs</param>
        public AuditDbContext(DbContextOptions<AuditDbContext> options)
            : base(options) 
        {
            ChangeTracker.LazyLoadingEnabled = false;
        }

        /// <summary>
        /// Lifecycle method triggers when the model is being created
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            BuildAuditModel(modelBuilder);
        }

        /// <summary>
        /// Builds the Audit model.
        /// </summary>
        /// <param name="modelBuilder">The model builder to be used to create the Audit table schema.</param>
        private void BuildAuditModel(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Domain.Core.Entities.AuditEntity>(builder =>
            {
                builder.Property(a => a.Id).UseIdentityColumn().IsRequired();
                builder.Property(a => a.AuditDateTimeUtc).IsRequired();
                builder.Property(a => a.AuditType).HasMaxLength(30).IsRequired();
                builder.Property(a => a.AuditUser).HasMaxLength(50).IsRequired();
                builder.Property(a => a.ChangedColumns).IsRequired();
                builder.Property(a => a.KeyValues).IsRequired();
                builder.Property(a => a.NewValues).IsRequired();
                builder.Property(a => a.OldValues).IsRequired();
                builder.Property(a => a.TableName).IsRequired();
                builder.Property(a => a.IsActive).HasDefaultValue(true).IsRequired();
            });

        }

        /// <summary>
        /// Gets or sets the audit.
        /// </summary>
        public DbSet<Domain.Core.Entities.AuditEntity> Audits { get; set; }

        /// <summary>
        /// Gets or sets the Table.
        /// </summary>AuditUserEntity
        public DbSet<AuditTableEntity> AuditTables { get; set; }

        /// <summary>
        /// Gets or sets the Table.
        /// </summary>
        public DbSet<AuditUserEntity> AuditUsers { get; set; }
    }
}
