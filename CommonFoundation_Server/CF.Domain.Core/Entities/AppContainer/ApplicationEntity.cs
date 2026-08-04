using System.Collections.Generic;

namespace CF.Domain.Core.Entities.AppContainer
{
    /// <summary>
    /// The application entity.
    /// </summary>
    public class ApplicationEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the modules.
        /// </summary>
        public ICollection<ScreenEntity> Screens { get; set; }
        
        public ICollection<ReportEntity> ReportUILabels { get; set; }
        
        public ICollection<RoleApplicationEntity> RoleApplications { get; set; }

        public ICollection<ApplicationReportEntity> ApplicationReport { get; set; }

    }
}
