using CF.Audit.Api.Models;
using System;

namespace CF.Audit.Api.Helpers
{
    /// <summary>
    /// The audit entry converter.
    /// Converts business audits to audit entity.
    /// </summary>
    public static class AuditEntryConverter
    {
        /// <summary>
        /// Converts export log model to audit entity.
        /// </summary>
        /// <param name="userName">The user name.</param>
        /// <param name="model">The export log model.</param>
        /// <returns>A Domain.Core.Entities.Audit object.</returns>
        public static Domain.Core.Entities.AuditEntity ToAudit(string userName, ExportLogModel model)
        {
            var audit = new Domain.Core.Entities.AuditEntity
            {
                AuditDateTimeUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                AuditType = model.AuditType,
                AuditUser = userName,
                TableName = model.ScreenName,
                KeyValues = string.Empty,
                OldValues = string.Empty,
                NewValues = model.FilterExpression,
                ChangedColumns = string.Empty
            };
            return audit;
        }
    }
}
