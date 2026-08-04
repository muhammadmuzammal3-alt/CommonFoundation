using System.Collections.Generic;

namespace CF.ReportsManager.Api.Models
{
    /// <summary>
    /// The reports model
    /// </summary>
    public class ReportsModel : AdminReportsModel
    {
        /// <summary>
        /// Gets or sets the list of roles
        /// </summary>
        public List<int> RolesIds { get; set; }

        /// <summary>
        /// Gets or sets the list of applications
        /// </summary>
        public List<int> ApplicationIds { get; set; }
    }
}
