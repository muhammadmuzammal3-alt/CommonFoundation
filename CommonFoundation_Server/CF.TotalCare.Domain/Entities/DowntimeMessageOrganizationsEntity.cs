using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class DowntimeMessageOrganizationsEntity: CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the DowntimeMessageId.
        /// </summary>
        public long DowntimeMessageCategoryId { get; set; }

        /// <summary>
        /// Gets or sets the OrganizationId .
        /// </summary>
        public long OrganizationId { get; set; }

        public DowntimeMessageCategoryEntity DowntimeMessageCategory { get; set; }

    }
}
