using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models.MetaData
{
    /// <summary>
    /// ContactBulkUpdateModel
    /// </summary>
    public class ContactBulkUpdateModel
    {
        /// <summary>
        /// Gets or sets the GlobalMessage Ids.
        /// </summary>
        [Required]
        public List<int> ContactIds { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        public bool? Status { get; set; }

        /// <summary>
        /// ContactTypeIds
        /// </summary>
        public List<int> ContactTypeIds { get; set; }

        /// <summary>
        /// OrganizationIds
        /// </summary>
        public List<int> OrganizationIds { get; set; }
    }
}
