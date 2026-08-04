using CF.Shared.Models.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The Holiday Profile Model.
    /// </summary>
    public class HolidayProfileModel: HolidayProfileReadModel
    {
        /// <summary>
        /// Gets or sets the organization.
        /// </summary>
        public LocationOrganizationModel Organization { get; set; }

        /// <summary>
        /// Gets or sets the holiday profile detail.
        /// </summary>
        public List<HolidayProfileDetailModel> Detail { get; set; }

        public List<ServicePointModel> ServicePoints { get; set; }

        public List<ServicePointGroupModel> ServicePointGroups { get; set; }
    }
}
