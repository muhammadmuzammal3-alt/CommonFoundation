using CF.Shared.Models.Privileges.AppContainer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Privileges
{
    public class ApplicationsReportModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the RoleId.
        /// </summary>
        public int ReportId { get; set; }

        /// <summary>
        /// Gets or sets the ReportId
        /// </summary>
        public int ApplicationId { get; set; }

        public virtual ApplicationModel Application { get; set; }
    }
}
