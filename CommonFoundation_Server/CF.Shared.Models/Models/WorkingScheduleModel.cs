
using CF.Shared.Models.Models;
using System.Collections.Generic;

namespace CF.Shared.Models
{
    /// <summary>
    /// The working schedule Model.
    /// </summary>
    public class WorkingScheduleModel : WorkingScheduleReadModel
    {
        /// <summary>
        /// Gets or sets the organization id.
        /// </summary>
        public int? OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the organization.
        /// </summary>
        public LocationOrganizationModel Organization { get; set; }

        /// <summary>
        /// Gets or sets the working schedule detail.
        /// </summary>
        public List<WorkingScheduleDetailModel> Detail { get; set; }

        public List<ServicePointModel> ServicePoints { get; set; }

        public List<ServicePointGroupModel> ServicePointGroups { get; set; }
    }
}
