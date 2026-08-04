using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class DowntimeMessageCategoryAddModel
    {
        /// <summary>
        /// Gets or sets the ShortDescription.
        /// </summary>
        public string ShortDescription { get; set; }

        /// <summary>
        /// Gets or sets the LongDescription.
        /// </summary>
        public string LongDescription { get; set; }

        /// <summary>
        /// Gets or sets the OrganizationIds.
        /// </summary>
        public List<int> OrganizationIds { get; set; }
    }
}
