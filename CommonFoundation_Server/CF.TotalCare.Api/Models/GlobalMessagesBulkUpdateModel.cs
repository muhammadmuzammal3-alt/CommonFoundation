using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when updating existing Global messages.
    /// </summary>
    public class GlobalMessagesBulkUpdateModel : GlobalMessagesBulkUpdateModelBase
    {
        /// <summary>
        /// Gets or sets the GlobalMessage Ids.
        /// </summary>
        [Required]
        public long[] GlobalMessageIds { get; set; }
    }
}
