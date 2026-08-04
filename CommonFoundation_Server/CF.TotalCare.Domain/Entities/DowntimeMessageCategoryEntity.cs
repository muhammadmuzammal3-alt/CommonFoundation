using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class DowntimeMessageCategoryEntity: CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the ShortDescription.
        /// </summary>
        public string ShortDescription { get; set; }

        /// <summary>
        /// Gets or sets the LongDescription .
        /// </summary>
        public string LongDescription { get; set; }

        /// <summary>
        /// Gets or sets the DowntimeCategorySetup.
        /// </summary>
        public ICollection<DowntimeCategorySetupEntity> DowntimeCategorySetup { get; set; }

        /// <summary>
        /// Gets or sets the DowntimeMessageOrganizations.
        /// </summary>
        public ICollection<DowntimeMessageOrganizationsEntity> DowntimeMessageOrganizations { get; set; }

        /// <summary>
        /// Gets or sets the TotalCareServicePoints.
        /// </summary>
        public virtual ICollection<TotalCareServicePointEntity> TotalCareServicePoints { get; set; }

    }
}
