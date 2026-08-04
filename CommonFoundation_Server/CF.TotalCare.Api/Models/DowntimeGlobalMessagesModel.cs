using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class DowntimeGlobalMessagesModel
    {
        /// <summary>
        /// Gets or sets the DowntimeMessageId.
        /// </summary>
        public long DowntimeCategorySetupId { get; set; }

        /// <summary>
        /// Gets or sets the OrganizationId .
        /// </summary>
        public List<long> GlobalMessageIds { get; set; }
    }
}
