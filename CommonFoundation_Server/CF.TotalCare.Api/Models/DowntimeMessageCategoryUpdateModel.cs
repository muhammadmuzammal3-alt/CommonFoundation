using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class DowntimeMessageCategoryUpdateModel: DowntimeMessageCategoryAddModel
    {
        /// <summary>
        /// Gets or sets the ShortDescription.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the LongDescription .
        /// </summary>
        public bool? IsActive { get; set; }
      
     
    }
}
